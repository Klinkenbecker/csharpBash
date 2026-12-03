using System.Text;
using System.Text.RegularExpressions;

namespace Bash.Evaluator;

/// <summary>
/// grep (BRE/ERE/PCRE/fixed, context, -o, -m, -r with include/exclude, counts, file lists)
/// and sed (addresses incl. ranges, s///, y, a/i/c, d/D/p/P/n/N/q/Q/=/l, hold space,
/// branches/labels, blocks, -i in-place, -s, -z). Strict option parsing throughout.
/// </summary>
public sealed partial class Builtins
	{
	// ── POSIX regex → .NET ──────────────────────────────────────────────────────

	/// <summary>Translate a POSIX Basic Regular Expression to .NET syntax: `\(` `\)` `\{` `\}`
	/// `\+` `\?` `\|` are operators and their bare forms literals; `\&lt;` `\&gt;` → `\b`;
	/// `[[:alpha:]]` classes are expanded. Used by grep/sed in their default mode. An anchoring `$` is `\z` (the very end;
	/// .NET's `$` also matches before a final newline: bugs list 36), or `$` for sed's M flag.</summary>
	private static string BreToNet(string pat, bool multiline = false)
		{
		// POSIX/GNU: `^` anchors only at the start of the RE or right after `\(` / `\|`, and `$` only
		// at the end or right before `\)` / `\|`; elsewhere both are literals. A `*` at a start (also
		// after an anchoring `^`) is a literal. .NET treats `^`/`$` as anchors anywhere and rejects a
		// leading `*`, so `s/^REV=$(hg id -n)$/.../` silently matched nothing (2026-10-05).
		var sb = new StringBuilder(pat.Length + 8);
		bool start = true;   // at the start of the RE, of a `\(` group, or of a `\|` branch
		for (int i = 0; i < pat.Length; i++)
			{
			char c = pat[i];
			if (c == '\\' && i + 1 < pat.Length)
				{
				char n = pat[++i];
				if (n is '(' or '|') { sb.Append(n); start = true; continue; }
				if (n is ')' or '{' or '}' or '+' or '?') sb.Append(n);
				else if (n is '<' or '>') sb.Append("\\b");
				else sb.Append('\\').Append(n);
				start = false;
				continue;
				}
			if (c == '^') { sb.Append(start ? "^" : "\\^"); continue; }   // `^*`: the `*` is still at a start
			if (c == '$')
				{
				bool anchor = i == pat.Length - 1
				              || (i + 2 < pat.Length && pat[i + 1] == '\\' && pat[i + 2] is ')' or '|');
				sb.Append(anchor ? (multiline ? "$" : "\\z") : "\\$");
				start = false;
				continue;
				}
			if (c == '*' && start) { sb.Append("\\*"); start = false; continue; }
			if (c == '[') i = AppendBracket(pat, i, sb);
			else if (c is '(' or ')' or '{' or '}' or '+' or '?' or '|') sb.Append('\\').Append(c);
			else sb.Append(c);
			start = false;
			}
		return sb.ToString();
		}

	/// <summary>The named group carrying a `\K` branch's reported part (see <see cref="PcreToNet"/>).</summary>
	internal const string KeepGroup = "csbashKeep";

	/// <summary>PCRE → .NET: identity, except `\K` ("keep": the reported match starts here), which .NET
	/// lacks ("Unrecognized escape sequence \K", reported 2026-10-05). In each top-level branch,
	/// `X\KY` becomes `X(?&lt;csbashKeep&gt;Y)`: the whole of XY is matched and consumed, as PCRE does,
	/// and `-o` reports the group (<see cref="KeptSpan"/>). A lookbehind `(?&lt;=X)Y` was tried first and
	/// rejected: it does not consume X, so `\w+ \K\w+` over "public void Alpha()" also matched
	/// "Alpha", which PCRE does not. The last `\K` of a branch wins, as in PCRE. A `\K` inside a group
	/// is refused loudly. `\Q...\E` is resolved first (<see cref="UnquotePcre"/>).</summary>
	private static string PcreToNet(string pat)
		{
		pat = EndAnchors(UnquotePcre(pat));
		if (!pat.Contains("\\K")) return pat;
		var branches = new List<(int Start, int End, List<int> Keeps)>();
		int depth = 0, branchStart = 0;
		var keeps = new List<int>();
		for (int i = 0; i < pat.Length; i++)
			{
			char c = pat[i];
			if (c == '\\' && i + 1 < pat.Length)
				{
				if (pat[i + 1] == 'K')
					{
					if (depth != 0) throw new ArgumentException("\\K inside a group is not supported");
					keeps.Add(i);
					}
				i++;
				continue;
				}
			if (c == '[')
				{
				int j = i + 1;
				if (j < pat.Length && pat[j] == '^') j++;
				if (j < pat.Length && pat[j] == ']') j++;
				while (j < pat.Length && pat[j] != ']') { if (pat[j] == '\\') j++; j++; }
				i = j;
				continue;
				}
			if (c == '(') depth++;
			else if (c == ')') depth--;
			else if (c == '|' && depth == 0) { branches.Add((branchStart, i, keeps)); keeps = []; branchStart = i + 1; }
			}
		branches.Add((branchStart, pat.Length, keeps));

		var sb = new StringBuilder(pat.Length + 16 * branches.Count);
		foreach (var (bs, be, ks) in branches)
			{
			if (sb.Length > 0 || bs > 0) sb.Append('|');
			if (ks.Count == 0) { sb.Append(pat, bs, be - bs); continue; }
			int last = ks[^1];
			for (int i = bs; i < last; i++)
				{
				if (ks.Contains(i)) { i++; continue; }   // an earlier \K of this branch: dropped
				sb.Append(pat[i]);
				}
			sb.Append("(?<").Append(KeepGroup).Append('>').Append(pat, last + 2, be - (last + 2)).Append(')');
			}
		return sb.ToString();
		}

	/// <summary>PCRE's literal quoting, which .NET lacks ("Unrecognized escape sequence \Q", c-parser-ac
	/// 2026-10-31): the text between `\Q` and `\E` becomes escaped literals, to the end of the pattern when
	/// no `\E` follows; a `\E` with no `\Q` is dropped; `\\Q` stays an escaped backslash then Q. All as
	/// PCRE (GNU grep -P), inside a class too.</summary>
	private static string UnquotePcre(string pat)
		{
		if (!pat.Contains("\\Q") && !pat.Contains("\\E")) return pat;
		var sb = new StringBuilder(pat.Length + 16);
		for (int i = 0; i < pat.Length; i++)
			{
			char c = pat[i];
			if (c != '\\' || i + 1 >= pat.Length) { sb.Append(c); continue; }
			char n = pat[++i];
			if (n == 'E') continue;
			if (n != 'Q') { sb.Append(c).Append(n); continue; }
			int end = pat.IndexOf("\\E", i + 1, StringComparison.Ordinal);
			int stop = end < 0 ? pat.Length : end;
			for (int k = i + 1; k < stop; k++) AppendPcreLiteral(sb, pat[k]);
			i = end < 0 ? pat.Length : end + 1;
			}
		return sb.ToString();
		}

	/// <summary>One character as a .NET literal, the same inside a class and out: a blank or control
	/// character as `\xHH` (so `(?x)` keeps a quoted space), other ASCII punctuation backslash-escaped,
	/// letters, digits, `_` and non-ASCII as they are (.NET refuses an escaped word character).</summary>
	private static void AppendPcreLiteral(StringBuilder sb, char c)
		{
		if (c <= ' ' || c == '\x7f') sb.Append("\\x").Append(((int)c).ToString("x2"));
		else if (c < 0x80 && !char.IsLetterOrDigit(c) && c != '_') sb.Append('\\').Append(c);
		else sb.Append(c);
		}

	/// <summary>The part of a match grep reports: the `\K` group when the matching branch had one.</summary>
	private static (int Index, string Value) KeptSpan(Match m)
		{
		var g = m.Groups[KeepGroup];
		return g.Success ? (g.Index, g.Value) : (m.Index, m.Value);
		}

	/// <summary>ERE → .NET: mostly identity, plus POSIX classes and `\&lt;` `\&gt;`. A `*` at the start
	/// of the RE, a group or a branch is a literal, as in GNU (.NET rejected it). `$` is `\z`, or `$` for sed's M flag
	/// (see <see cref="BreToNet"/>).</summary>
	private static string EreToNet(string pat, bool awk = false, bool multiline = false)
		{
		var sb = new StringBuilder(pat.Length + 8);
		bool start = true;
		for (int i = 0; i < pat.Length; i++)
			{
			char c = pat[i];
			if (c == '\\' && i + 1 < pat.Length)
				{
				char n = pat[++i];
				if (n is '<' or '>') sb.Append("\\b");
				else sb.Append('\\').Append(n);
				start = false;
				continue;
				}
			if (c == '*' && start) { sb.Append("\\*"); start = false; continue; }
			if (c == '[') { i = AppendBracket(pat, i, sb, awk); start = false; continue; }
			if (c == '$') { sb.Append(multiline ? "$" : "\\z"); start = false; continue; }
			sb.Append(c);
			start = c is '(' or '|' or '^';
			}
		return sb.ToString();
		}

	/// <summary>A POSIX class's members as the inside of a .NET character class, as GNU reads them in a UTF-8 locale
	/// (<see cref="PosixClasses"/>; ASCII until 2026-11-07); null for a name that is not a class.</summary>
	internal static string? PosixClass(string name) => name == "word" ? "\\w" : PosixClasses.NetSet(name);

	/// <summary>`[[ =~ ]]`'s pattern (bash hands it to glibc's ERE) made .NET's. Only its bracket expressions change:
	/// a POSIX class becomes its members (<see cref="PosixClass"/>), `[=c=]` and `[.c.]` the character c, a `]` first in
	/// the set stays a member. Everything else passes as written: what glibc and .NET already read alike was measured
	/// (`\d`, alternation, `*?`, a `\` escaping inside a set, as bash's own quoting leaves it). Outside a set `\x` is one
	/// unit, so ExpandToRegex's escaped quoted text (`\[`) never opens one. Until 2026-11-07 the pattern reached .NET
	/// untranslated: `[[:digit:]]` was the set `[:digt` then a `]`, so `[[ 5 =~ [[:digit:]] ]]` failed and
	/// `[[ 'a]' =~ ^[[:alpha:]]$ ]]` matched (guy-e3's review). Throws ArgumentException for an unknown class or a
	/// longer collating symbol, which glibc refuses too (status 2).</summary>
	internal static string PosixBrackets(string re)
		{
		if (re.IndexOf('[') < 0) return re;
		var sb = new StringBuilder(re.Length + 16);
		for (int i = 0; i < re.Length; i++)
			{
			char c = re[i];
			if (c == '\\' && i + 1 < re.Length) { sb.Append(c).Append(re[++i]); continue; }
			int close = c == '[' ? BracketClose(re, i) : -1;
			if (close < 0) { sb.Append(c); continue; }   // not a set, or unterminated: as written
			sb.Append('[');
			int p = i + 1;
			if (re[p] == '^') { sb.Append('^'); p++; }
			if (re[p] == ']') { sb.Append("\\]"); p++; }
			while (p < close)
				{
				if (re[p] == '\\' && p + 1 < close) { sb.Append(re, p, 2); p += 2; continue; }
				if (re[p] == '[' && re[p + 1] is ':' or '=' or '.')
					{
					char kind = re[p + 1];
					int end = re.IndexOf(kind + "]", p + 2, StringComparison.Ordinal);
					if (end < 0 || end >= close) { sb.Append(re[p++]); continue; }   // no closing `:]`: a plain `[`
					var name = re[(p + 2)..end];
					if (kind == ':') sb.Append(PosixClass(name) ?? throw new ArgumentException($"invalid character class [:{name}:]"));
					else if (name.Length == 1) sb.Append(name[0] is '\\' or ']' or '[' or '^' or '-' ? "\\" + name : name);
					else throw new ArgumentException($"invalid collating element [{kind}{name}{kind}]");
					p = end + 2;
					continue;
					}
				sb.Append(re[p++]);
				}
			sb.Append(']');
			i = close;
			}
		return sb.ToString();
		}

	/// <summary>Each `$` outside a set and not escaped as `\z`, the very end: .NET's `$` also matches before a final newline
	/// (bugs list 36, 2026-12-03). For `[[ =~ ]]` (glibc's ERE, before <see cref="PosixBrackets"/>) and grep -P (GNU grep
	/// gives 0 for `a$` over the -z record "a\n"). A pattern that turns on PCRE's multiline mode (`(?m)`, `(?im:`) is left
	/// as written.</summary>
	internal static string EndAnchors(string re)
		{
		if (re.IndexOf('$') < 0 || Regex.IsMatch(re, @"\(\?[a-zA-Z-]*m")) return re;
		var sb = new StringBuilder(re.Length + 4);
		for (int i = 0; i < re.Length; i++)
			{
			char c = re[i];
			if (c == '\\' && i + 1 < re.Length) { sb.Append(c).Append(re[++i]); continue; }
			int close = c == '[' ? BracketClose(re, i) : -1;
			if (close >= 0) { sb.Append(re, i, close - i + 1); i = close; continue; }
			if (c == '$') sb.Append("\\z");
			else sb.Append(c);
			}
		return sb.ToString();
		}

	/// <summary>Whether <paramref name="re"/> ends inside an open bracket expression (`a[b` yes, `a[b]` and `a\[b` no).</summary>
	internal static bool EndsInsideSet(string re)
		{
		for (int i = 0; i < re.Length; i++)
			{
			if (re[i] == '\\') { i++; continue; }
			if (re[i] != '[') continue;
			int close = BracketClose(re, i);
			if (close < 0) return true;
			i = close;
			}
		return false;
		}

	/// <summary>The index of the `]` closing the set opened at <paramref name="open"/>, or -1: a `]` right after `[` or
	/// `[^` is a member, `[:x:]` `[=x=]` `[.x.]` are skipped whole, `\x` is one unit (as .NET and bash's quoting read it).</summary>
	private static int BracketClose(string re, int open)
		{
		int k = open + 1;
		if (k < re.Length && re[k] == '^') k++;
		if (k < re.Length && re[k] == ']') k++;
		for (; k < re.Length; k++)
			{
			if (re[k] == '\\') { k++; continue; }
			if (re[k] == '[' && k + 1 < re.Length && re[k + 1] is ':' or '=' or '.')
				{
				int end = re.IndexOf(re[k + 1] + "]", k + 2, StringComparison.Ordinal);
				if (end > 0) { k = end + 1; continue; }
				}
			if (re[k] == ']') return k;
			}
		return -1;
		}

	/// <summary>Copy a bracket expression starting at <paramref name="i"/>, expanding POSIX
	/// classes; returns the index of the closing bracket (or of `[` when unterminated).</summary>
	private static int AppendBracket(string pat, int i, StringBuilder sb, bool awk = false)
		{
		int j = i + 1;
		if (j < pat.Length && pat[j] == '^') j++;
		if (j < pat.Length && pat[j] == ']') j++;
		int close = -1;
		for (int k = j; k < pat.Length; k++)
			{
			if (pat[k] == '[' && k + 1 < pat.Length && pat[k + 1] == ':')
				{
				int end = pat.IndexOf(":]", k + 2, StringComparison.Ordinal);
				if (end > 0) { k = end + 1; continue; }
				}
			// awk reads `\]` and `\[` inside a set as the bracket itself (gawk; facts-8a, 2026-11-14: `[\]]` closed at the
			// escaped `]`), so its scan steps over an escaped character; grep and sed keep POSIX's literal backslash
			if (awk && pat[k] == '\\' && k + 1 < pat.Length) { k++; continue; }
			if (pat[k] == ']') { close = k; break; }
			}
		if (close < 0) { sb.Append("\\["); return i; }
		var body = pat[(i + 1)..close];
		sb.Append('[');
		int p = 0;
		if (p < body.Length && body[p] == '^') { sb.Append('^'); p++; }
		for (; p < body.Length; p++)
			{
			if (body[p] == '[' && p + 1 < body.Length && body[p + 1] == ':')
				{
				int end = body.IndexOf(":]", p + 2, StringComparison.Ordinal);
				if (end > 0)
					{
					sb.Append(PosixClass(body[(p + 2)..end]) ?? "");
					p = end + 1;
					continue;
					}
				}
			char bc = body[p];
			if (bc == '\\' && p + 1 < body.Length)
				{
				// GNU sed/grep extension: \t \n \r \f \v \\ \] inside a bracket expression
				char n = body[p + 1];
				string? esc = n switch { 't' => "\\t", 'n' => "\\n", 'r' => "\\r", 'f' => "\\f", 'v' => "\\v", '\\' => "\\\\", ']' => "\\]", _ => null };
				if (esc is null && awk && n == '[') esc = "\\[";   // awk: `\[` in a set is `[` (gawk)
				if (esc is not null) { sb.Append(esc); p++; continue; }
				sb.Append("\\\\"); continue;
				}
			if (bc is '\\' or '[') sb.Append('\\').Append(bc);
			else if (bc == ']' && p == 0) sb.Append("\\]");
			else sb.Append(bc);
			}
		sb.Append(']');
		return close;
		}

	private static Regex MakeRegex(string pattern, bool ere, bool pcre, bool fixedStr, bool icase, bool wholeWord, bool wholeLine)
		{
		string pat = fixedStr ? Regex.Escape(pattern) : pcre ? PcreToNet(pattern) : ere ? EreToNet(pattern) : BreToNet(pattern);
		if (wholeWord) pat = $@"(?<![\w])(?:{pat})(?![\w])";
		if (wholeLine) pat = $"^(?:{pat})\\z";
		var opts = RegexOptions.CultureInvariant | (icase ? RegexOptions.IgnoreCase : RegexOptions.None);
		return new Regex(pat, opts);
		}

	/// <summary>A literal every match of the (valid) .NET pattern <paramref name="p"/> must contain, or null when none is
	/// sure: grep skips a line without it before running the regex, as GNU skips by its "must" strings (bugs list 5,
	/// 2026-11-24: `.{0,300}"unsigned", "invalid".{0,200}` made .NET's backtracking try every start of every line, ~135x
	/// GNU). Conservative by construction, as a wrong literal loses matches: only a character at the top level, outside
	/// any group or set and not followed by a quantifier, counts; a run of them is one literal, the longest is taken.
	/// Top-level alternation, any `(?` (inline options among them), an escape other than punctuation or a known
	/// one-character class, a `]` first in a set, a `[` inside one, or a `{` that is no quantifier: null. Case-sensitive
	/// patterns only (the caller's to ensure).</summary>
	internal static string? RequiredLiteral(string p)
		{
		if (p.Contains("(?", StringComparison.Ordinal)) return null;
		string best = "";
		var run = new StringBuilder();
		int depth = 0;
		for (int i = 0; i < p.Length; )
			{
			char c = p[i];
			bool literal = false;
			char value = c;
			if (c == '\\')
				{
				if (i + 1 >= p.Length) return null;
				char n = p[i + 1];
				if (n < 128 && !char.IsAsciiLetterOrDigit(n)) { literal = true; value = n; }
				else if ("dDwWsSbBAzZGtnrfvea".IndexOf(n) < 0) return null;   // \x41, \p{L}, \k<n>, a backreference...
				i += 2;
				}
			else if (c == '[')
				{
				int k = i + 1;
				if (k < p.Length && p[k] == '^') k++;
				if (k < p.Length && p[k] == ']') return null;
				for (; k < p.Length && p[k] != ']'; k++)
					{
					if (p[k] == '\\') k++;
					else if (p[k] == '[') return null;   // a subtraction, or anything nested: not read here
					}
				if (k >= p.Length) return null;
				i = k + 1;
				}
			else if (c == '(')
				{
				if (run.Length > best.Length) best = run.ToString();
				run.Clear();
				depth++; i++;
				continue;   // the group's own quantifier is read at its `)`
				}
			else if (c == ')') { if (--depth < 0) return null; i++; }
			else if (c == '|') { if (depth == 0) return null; i++; continue; }
			else if (c is '*' or '+' or '?' or '{') return null;   // a quantifier on nothing: not this reader's
			else { literal = c is not ('.' or '^' or '$'); i++; }
			// the token's quantifier, if any: `*`, `+`, `?`, `{n}`, `{n,}`, `{n,m}`, then a lazy `?`
			bool quantified = false;
			if (i < p.Length && p[i] is '*' or '+' or '?') { quantified = true; i++; }
			else if (i < p.Length && p[i] == '{')
				{
				int k = i + 1, digits = k;
				while (k < p.Length && char.IsAsciiDigit(p[k])) k++;
				if (k == digits) return null;
				if (k < p.Length && p[k] == ',') { k++; while (k < p.Length && char.IsAsciiDigit(p[k])) k++; }
				if (k >= p.Length || p[k] != '}') return null;
				quantified = true; i = k + 1;
				}
			if (quantified && i < p.Length && p[i] == '?') i++;
			if (depth > 0) continue;
			if (literal && !quantified) { run.Append(value); continue; }
			if (run.Length > best.Length) best = run.ToString();
			run.Clear();
			}
		if (depth != 0) return null;
		if (run.Length > best.Length) best = run.ToString();
		return best.Length > 0 ? best : null;
		}

	// ═══════════════════════════════════════════════════════════════════════════
	// grep
	// ═══════════════════════════════════════════════════════════════════════════

	private int Grep(List<string> args)
		{
		var o = Opts.Parse("grep", args, "ivncLlwxFEGPrRqshHoabm:A:B:C:e:f:zZUITd:D:",
			["ignore-case:i", "no-ignore-case", "invert-match:v", "line-number:n", "count:c", "files-without-match:L", "files-with-matches:l",
			 "word-regexp:w", "line-regexp:x", "fixed-strings:F", "extended-regexp:E", "basic-regexp:G", "perl-regexp:P", "recursive:r",
			 "dereference-recursive:R", "quiet:q", "silent:q", "no-messages:s", "no-filename:h", "with-filename:H", "only-matching:o",
			 "text:a", "byte-offset:b", "max-count=:m", "after-context=:A", "before-context=:B", "context=:C", "regexp=:e", "file=:f",
			 "null-data:z", "null:Z", "binary:U", "initial-tab:T", "include=", "exclude=", "exclude-dir=", "color", "color=", "colour", "colour=",
			 "label=", "line-buffered", "binary-files=", "directories=:d", "devices=:D", "exclude-from=", "no-group-separator", "group-separator="],
			allowNumeric: true);
		bool icase = o.Has('i') && !o.HasLong("no-ignore-case"), invert = o.Has('v'), lineNum = o.Has('n'), count = o.Has('c'), filesWithout = o.Has('L'), filesWith = o.Has('l'),
		     wordMatch = o.Has('w'), lineMatch = o.Has('x'), fixedStr = o.Has('F'), ere = o.Has('E'), pcre = o.Has('P'), recursive = o.Has('r') || o.Has('R'),
		     quiet = o.Has('q'), noMessages = o.Has('s'), noFilename = o.Has('h'), withFilename = o.Has('H'), onlyMatching = o.Has('o'), text = o.Has('a'),
		     byteOffset = o.Has('b'), nullData = o.Has('z'), nullAfterName = o.Has('Z'), lineBuffered = o.HasLong("line-buffered");
		// a negative count is no limit, as GNU's; a non-number is its "invalid max count", exit 2 (it was rc 1, no word)
		int maxCount = o.Int('m', -1, int.MinValue, (_, _) => "grep: invalid max count", 2);
		if (maxCount == 0) return 1;   // -m 0: GNU reads nothing and prints nothing, -c included (it was no limit)
		// GNU's refusal (2026-10-30), exit 2: a bad -A/-B was taken as 0, a bad -C threw
		static string BadContext(string v, IntProblem _) => $"grep: {v}: invalid context length argument";
		int after = o.Int('A', 0, 0, BadContext, 2), before = o.Int('B', 0, 0, BadContext, 2);
		if (o.Get('C') is not null) after = before = o.Int('C', 0, 0, BadContext, 2);
		if (o.Numeric is not null) { after = before = int.Parse(o.Numeric, System.Globalization.CultureInfo.InvariantCulture); }
		bool skipBinary = o.Has('I') || o.GetLong("binary-files") == "without-match";
		string groupSep = o.HasLong("no-group-separator") ? "" : (o.GetLong("group-separator") ?? "--");
		var includes = o.All('\0').ToList(); // placeholder, filled below
		includes = GetLongAll(args, "--include");
		var excludes = GetLongAll(args, "--exclude");
		var excludeDirs = GetLongAll(args, "--exclude-dir");
		if (o.GetLong("directories") is "skip") { }

		var patterns = new List<string>();
		foreach (var p in o.All('e')) patterns.AddRange(p.Split('\n'));
		foreach (var f in o.All('f'))
			{
			// a pattern file is lines: a Windows program's CRLF ends one (DECISIONS 2026-11-05 "RULED: … CRLF")
			try { patterns.AddRange(ShellEncoding.ReadAllLines(csPath.Of(f).ForFiles).Select(ShellEncoding.CrlfBody)); }
			catch (Exception ex) { Console.Error.WriteLine($"grep: {f}: {IoError(ex)}"); return 2; }
			}
		var operands = new List<string>(o.Operands);
		// -e / -f given but no pattern from them (an empty -f file): ZERO patterns, which match nothing (GNU: "The empty
		// file contains zero patterns, and therefore matches nothing"); GNU 3.7 then reads nothing unless -v or -L, not even
		// to report a missing file. It was taken for "no pattern given": the first operand became the pattern, or the usage
		// text, rc 2 (kes-install-43, 2026-10-31: `grep -vxFf seen.txt` while seen.txt was still empty).
		bool zeroPatterns = patterns.Count == 0 && (o.All('e').Any() || o.All('f').Any());
		if (zeroPatterns && !invert && !filesWithout) return 1;
		if (patterns.Count == 0 && !zeroPatterns)
			{
			if (operands.Count == 0) { Console.Error.WriteLine("Usage: grep [OPTION]... PATTERNS [FILE]..."); return 2; }
			patterns.AddRange(operands[0].Split('\n'));
			operands.RemoveAt(0);
			}
		Regex re;
		string? must = null;   // a literal every match holds: a line without it is no match, the regex not run (bugs list 5)
		try
			{
			var alternatives = patterns.Select(p => fixedStr ? Regex.Escape(p) : pcre ? PcreToNet(p) : ere ? EreToNet(p) : BreToNet(p));
			string pat = zeroPatterns ? "(?!)" : patterns.Count == 1 ? alternatives.First() : "(?:" + string.Join(")|(?:", alternatives) + ")";
			if (patterns.Count == 1 && !zeroPatterns && !icase && !pcre)
				must = fixedStr ? (patterns[0].Length > 0 ? patterns[0] : null) : RequiredLiteral(pat);
			if (wordMatch) pat = $@"(?<![\w])(?:{pat})(?![\w])";
			if (lineMatch) pat = $"^(?:{pat})\\z";   // -z: a record may end in a newline, which -x does not take (bugs list 36)
			re = new Regex(pat, RegexOptions.CultureInvariant | (icase ? RegexOptions.IgnoreCase : RegexOptions.None));
			}
		catch (ArgumentException ex) { Console.Error.WriteLine($"grep: {ex.Message}"); return 2; }
		// a pattern that names the CR itself (`grep -c $'\r'`, a check for CRLF files) is matched against the whole line
		bool namesCr = patterns.Any(p => p.Contains('\r') || (pcre && p.Contains("\\r", StringComparison.Ordinal)));

		// inputs
		var inputs = new List<(string name, string? path)>();
		if (recursive)
			{
			foreach (var f in operands.Count == 0 ? ["."] : operands) GrepCollect(f, f, inputs, includes, excludes, excludeDirs, noMessages, operands.Count == 0);
			}
		else if (operands.Count == 0) inputs.Add((o.GetLong("label") ?? "(standard input)", null));
		else foreach (var f in operands) inputs.Add((f, f == "-" ? null : f));

		bool showName = withFilename || (!noFilename && (inputs.Count > 1 || recursive));
		bool anyMatch = false, errored = false;
		char nameSep = nullAfterName ? '\0' : ':';
		string term = nullData ? "\0" : "\n";

		foreach (var (name, path) in inputs)
			{
			if (path is not null && excludes.Count > 0 && excludes.Any(x => Glob.Match(x, Path.GetFileName(path)))) continue;
			if (path is not null && includes.Count > 0 && !includes.Any(x => Glob.Match(x, Path.GetFileName(path)))) continue;
			TextReader? reader = null;
			bool binary = false;
			try
				{
				if (path is null) reader = Console.In;
				else
					{
					var fs = csPath.Of(path).ForFiles;
					if (Directory.Exists(fs)) { if (!noMessages && !recursive) Console.Error.WriteLine($"grep: {name}: Is a directory"); if (!recursive) errored = true; continue; }
					if (!text && ShellFile.Device(fs) is null)   // a device has no length to probe: read as text
						{
						using var probe = ShellFile.OpenRead(fs);
						var buf = new byte[Math.Min(8192, probe.Length)];
						int n = probe.Read(buf, 0, buf.Length);
						binary = Array.IndexOf(buf, (byte)0, 0, n) >= 0;
						}
					if (binary && skipBinary) continue;
					reader = new LfReader(ShellFile.OpenInput(fs));   // LF-only lines, no BOM sniffing: bytes are data; files and devices
					}
				int lineNo = 0, matched = 0; long offset = 0;
				bool fileHadMatch = false;
				var beforeBuf = new Queue<(int no, long off, string text)>();
				int afterLeft = 0; int lastPrinted = 0; bool printedAny = false;
				string? line;
				var rdr = reader;
				Func<string?> next = nullData ? () => ReadUntil(rdr, '\0') : ShellEncoding.LineReaderFor(reader);
				while ((line = next()) is not null)
					{
					lineNo++;
					long lineOff = offset;
					offset += ShellEncoding.Utf8.GetByteCount(line) + 1;
					// a Windows program's CRLF: the CR is the line's end, not its text, so `$` and -x see the line without it;
					// the line is printed as it came, CRLF and all (DECISIONS 2026-11-05 "RULED: … CRLF")
					string body = nullData || namesCr ? line : ShellEncoding.CrlfBody(line);
					bool m = (must is null || body.Contains(must, StringComparison.Ordinal)) && re.IsMatch(body);
					if (invert) m = !m;
					if (!m)
						{
						if (afterLeft > 0 && !count && !filesWith && !filesWithout && !quiet)
							{
							PrintLine(name, lineNo, lineOff, line, '-', showName, lineNum, byteOffset, nameSep, term);
							afterLeft--; lastPrinted = lineNo;
							if (lineBuffered) Console.Out.Flush();
							}
						else if (before > 0)
							{
							beforeBuf.Enqueue((lineNo, lineOff, line));
							while (beforeBuf.Count > before) beforeBuf.Dequeue();
							}
						continue;
						}
					anyMatch = true; fileHadMatch = true; matched++;
					if (quiet) return 0;
					if (filesWith || filesWithout) break;
					if (count) { if (maxCount > 0 && matched >= maxCount) break; continue; }
					if (binary) { Console.WriteLine($"Binary file {name} matches"); break; }
					// context separator between non-adjacent groups
					if ((before > 0 || after > 0) && printedAny && groupSep.Length > 0)
						{
						int firstToPrint = beforeBuf.Count > 0 ? beforeBuf.Peek().no : lineNo;
						if (firstToPrint > lastPrinted + 1) Console.WriteLine(groupSep);
						}
					while (beforeBuf.Count > 0)
						{
						var (bno, boff, btext) = beforeBuf.Dequeue();
						if (bno > lastPrinted) PrintLine(name, bno, boff, btext, '-', showName, lineNum, byteOffset, nameSep, term);
						}
					if (onlyMatching)
						{
						foreach (Match mm in re.Matches(body))
							{
							var (ki, kv) = KeptSpan(mm);   // `\K` (-P): only the kept part is printed
							if (kv.Length > 0) PrintLine(name, lineNo, lineOff + ShellEncoding.Utf8.GetByteCount(line[..ki]), kv, ':', showName, lineNum, byteOffset, nameSep, term);
							}
						}
					else PrintLine(name, lineNo, lineOff, line, ':', showName, lineNum, byteOffset, nameSep, term);
					printedAny = true; lastPrinted = lineNo; afterLeft = after;
					// --line-buffered: each line goes on as it is printed, into a pipe too (`tail -f log | grep --line-buffered x`)
					if (lineBuffered) Console.Out.Flush();
					if (maxCount > 0 && matched >= maxCount) break;
					}
				if (count)
					{
					if (showName) Console.Out.Write(name + nameSep);
					Console.WriteLine(matched);
					}
				else if (filesWith && fileHadMatch) Console.Out.Write(name + (nullAfterName ? "\0" : "\n"));
				else if (filesWithout && !fileHadMatch) Console.Out.Write(name + (nullAfterName ? "\0" : "\n"));
				}
			catch (BrokenPipeException) { throw; }
			catch (Exception ex) { if (!noMessages) Console.Error.WriteLine($"grep: {name}: {IoError(ex)}"); errored = true; }
			finally { if (path is not null) reader?.Dispose(); }
			}
		return anyMatch ? 0 : errored ? 2 : 1;
		}

	private static List<string> GetLongAll(List<string> args, string name)
		{
		var list = new List<string>();
		for (int i = 0; i < args.Count; i++)
			{
			if (args[i] == "--") break;
			if (args[i].StartsWith(name + "=", StringComparison.Ordinal)) list.Add(args[i][(name.Length + 1)..]);
			else if (args[i] == name && i + 1 < args.Count) list.Add(args[++i]);
			}
		return list;
		}

	private static string? ReadUntil(TextReader r, char delim)
		{
		var sb = new StringBuilder();
		int ch;
		while ((ch = r.Read()) >= 0)
			{
			if (ch == delim) return sb.ToString();
			sb.Append((char)ch);
			}
		return sb.Length > 0 ? sb.ToString() : null;
		}

	private static void PrintLine(string name, int lineNo, long offset, string text, char sep, bool showName, bool lineNum, bool byteOffset, char nameSep, string term)
		{
		var sb = new StringBuilder();
		if (showName) sb.Append(name).Append(nameSep == ':' ? sep : nameSep);
		if (lineNum) sb.Append(lineNo).Append(sep);
		if (byteOffset) sb.Append(offset).Append(sep);
		sb.Append(text).Append(term);
		Console.Out.Write(sb.ToString());
		}

	private static void GrepCollect(string path, string display, List<(string, string?)> inputs, List<string> includes, List<string> excludes, List<string> excludeDirs, bool quiet, bool implicitDot)
		{
		var fs = csPath.Of(path).ForFiles;
		if (File.Exists(fs)) { inputs.Add((display, path)); return; }
		if (!Directory.Exists(fs)) { if (!quiet) Console.Error.WriteLine($"grep: {display}: No such file or directory"); return; }
		string[] entries;
		try { entries = Directory.GetFileSystemEntries(fs); }
		catch (Exception ex) { if (!quiet) Console.Error.WriteLine($"grep: {display}: {IoError(ex)}"); return; }
		Array.Sort(entries, StringComparer.Ordinal);
		foreach (var e in entries)
			{
			var n = Path.GetFileName(e);
			bool isDir = Directory.Exists(e);
			if (isDir && excludeDirs.Any(x => Glob.Match(x, n))) continue;
			if (isDir && new DirectoryInfo(e).LinkTarget is not null) continue;
			var childDisplay = display == "." && implicitDot ? n : (display.EndsWith('/') ? display : display + "/") + n;
			var childPath = (path.EndsWith('/') ? path : path + "/") + n;
			if (isDir) GrepCollect(childPath, childDisplay, inputs, includes, excludes, excludeDirs, quiet, false);
			else inputs.Add((childDisplay, childPath));
			}
		}

	// ═══════════════════════════════════════════════════════════════════════════
	// sed
	// ═══════════════════════════════════════════════════════════════════════════

	private sealed class SedAddr
		{
		public int Kind;            // 0 none, 1 line, 2 last ($), 3 regex, 4 first~step, 5 zero (0,/re/)
		public int Num, Step;
		public Regex? Re;
		}

	/// <summary>sed's `e` (alone) and `s///e`: <paramref name="command"/> run in a fresh child shell, its output with one
	/// trailing newline dropped, as GNU's (bugs list 21).</summary>
	private string SedExec(string command) { var o = _eval.RunChildCapturing(command); return o.EndsWith('\n') ? o[..^1] : o; }

	private sealed class SedCmd
		{
		public SedAddr? A1, A2;
		public bool A2Plus, A2Tilde;   // addr1,+N  /  addr1,~N
		public bool Negate;
		public char Cmd;
		public string Text = "";        // a/i/c text, label, file, y sets
		public Regex? SRe;
		public string SRepl = "";
		public bool SGlobal, SPrint, SIcase, SExec;   // SExec: s///e, the result run as a command (bugs list 21)
		public int SNth;
		public string? SWriteFile;
		public int JumpTo = -1;         // for { : index of matching }, for b/t/T resolved label index
		public int QCode;
		public string YFrom = "", YTo = "";
		// range state (per command instance)
		public bool InRange; public int RangeEndLine;
		}

	private sealed class SedProgram
		{
		public List<SedCmd> Cmds = [];
		public Dictionary<string, int> Labels = new(StringComparer.Ordinal);
		/// <summary>`l`'s wrap width when it names none: -l N, else GNU's 70; 0 never wraps.</summary>
		public int LineLength = 70;
		public bool Crlf;   // a CRLF ends a line (DECISIONS 2026-11-05 "RULED: Windows programs' CRLF lines"); see SedNamesCr
		}

	private int Sed(List<string> args)
		{
		var o = Opts.Parse("sed", args, "ne:f:rEi::szul:", ["quiet:n", "silent:n", "expression=:e", "file=:f", "regexp-extended:E", "in-place::i", "separate:s", "null-data:z", "unbuffered:u", "line-length=:l", "posix", "debug", "sandbox", "follow-symlinks", "binary"]);
		bool noAuto = o.Has('n'), ere = o.Has('E') || o.Has('r'), separate = o.Has('s'), nullData = o.Has('z');
		bool inPlace = o.Has('i') || o.HasLong("in-place");
		string? backupSuffix = inPlace ? (o.Get('i') ?? o.GetLong("in-place")) : null;
		if (backupSuffix is { Length: 0 }) backupSuffix = null;
		var scripts = new List<string>();
		foreach (var e in o.All('e')) scripts.Add(e);
		foreach (var f in o.All('f'))
			{
			try { scripts.Add(ShellEncoding.ReadAllText(csPath.Of(f).ForFiles)); }
			catch (Exception ex) { Console.Error.WriteLine($"sed: couldn't open file {f}: {IoError(ex)}"); return 1; }
			}
		var files = new List<string>(o.Operands);
		if (scripts.Count == 0)
			{
			if (files.Count == 0) { Console.Error.WriteLine("Usage: sed [OPTION]... {script-only-if-no-other-script} [input-file]..."); return 1; }
			scripts.Add(files[0]); files.RemoveAt(0);
			}
		SedProgram prog;
		// a script that names the CR (`s/\r$//`, dos2unix's idiom) sees it as data, as before the CRLF rule
		var scriptText = string.Join("\n", scripts);
		bool crlf = !nullData && !SedNamesCr(scriptText);   // set on the program below
		try { prog = SedCompile(scriptText, ere); }
		catch (UnsupportedOptionException) { throw; }
		catch (Exception ex) { Console.Error.WriteLine($"sed: -e expression #1, char {(ex as SedSyntaxException)?.At ?? 0}: {ex.Message}"); return 1; }
		prog.Crlf = crlf;
		if (o.Get('l') is string ll)
			prog.LineLength = int.TryParse(ll, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var width)
				? width : throw new UnsupportedOptionException("sed", $"-l {ll}", "invalid line length");

		// Lines are read as the script asks for them: each file was read whole first, which failed over 2 GiB and never
		// ended on endless input (`yes | sed 3q`). What lasts across files is `shared`: the `w` files, opened (so
		// truncated) once at the start as GNU (-s and -i reopened them per file, keeping only the last file's lines;
		// a file never written kept stale content), and `q`, which ends the whole run (it ended only its file).
		// Hold space, ranges and line numbers start again with each file under -s and -i, as GNU and as before.
		char sep = nullData ? '\0' : '\n';
		using var shared = new SedShared(sep);
		shared.Stdout.Unbuffered = o.Has('u');
		foreach (var c in prog.Cmds)
			{
			string? wf = c.Cmd == 'w' ? c.Text : c.Cmd == 's' ? c.SWriteFile : null;
			if (wf is null) continue;
			try { shared.For(wf); }
			catch (Exception ex) { Console.Error.WriteLine($"sed: couldn't open file {wf}: {IoError(ex)}"); return 4; }
			}

		try { return SedFiles(prog, files, inPlace, separate, backupSuffix, noAuto, sep, shared); }
		// a runtime error (GNU's panic: `s//x/` before any regex has run) ends sed; under -i the file is left as it was
		catch (SedRuntimeException ex) { Console.Error.WriteLine($"sed: -e expression #1, char 0: {ex.Message}"); return 1; }
		}

	/// <summary>sed's files, in place, separately or as one stream (options parsed, the program compiled).</summary>
	private int SedFiles(SedProgram prog, List<string> files, bool inPlace, bool separate, string? backupSuffix, bool noAuto, char sep, SedShared shared)
		{
		if (inPlace)
			{
			if (files.Count == 0) { Console.Error.WriteLine("sed: no input files"); return 1; }
			int rc = 0;
			foreach (var f in files)
				{
				var p = csPath.Of(f).ForFiles;
				Stream src;
				try { src = ShellFile.OpenInput(p); }
				catch (Exception ex) { Console.Error.WriteLine($"sed: can't read {f}: {IoError(ex)}"); rc = 2; continue; }
				// GNU's way: the output goes to a temporary file beside the original, which then replaces it, so a
				// failure leaves the original whole (it was rewritten in place: a failed write lost it). File.Replace
				// keeps the original's attributes and ACL; with -i SUFFIX the backup is the original itself.
				string dir = Path.GetDirectoryName(Path.GetFullPath(p))!;
				string temp = Path.Combine(dir, "sed" + Path.GetRandomFileName().Replace(".", ""));
				int code;
				try
					{
					using (var input = new SedInput(new LfReader(src), f, sep) { Crlf = prog.Crlf })
					using (var w = new StreamWriter(ShellFile.Create(temp), ShellEncoding.Utf8) { NewLine = "\n" })
						code = SedRun(prog, input, new SedOut(w, sep), shared, noAuto);
					string? backup = backupSuffix is null ? null
						: backupSuffix.Contains('*') ? Path.Combine(dir, backupSuffix.Replace("*", Path.GetFileName(p))) : p + backupSuffix;
					File.Replace(temp, p, backup, ignoreMetadataErrors: true);
					}
				catch (Exception ex)
					{
					try { File.Delete(temp); } catch { }
					if (ex is BrokenPipeException or SedRuntimeException) throw;
					Console.Error.WriteLine($"sed: couldn't edit {f}: {IoError(ex)}");
					rc = 4;
					continue;
					}
				if (code != 0 || shared.Quit) return code != 0 ? code : rc;
				}
			return rc;
			}

		if (separate)
			{
			int rc = 0;
			foreach (var f in files.Count == 0 ? ["-"] : files)
				{
				using var input = new SedInput([f], sep) { Crlf = prog.Crlf };
				int code = SedRun(prog, input, shared.Stdout, shared, noAuto);
				rc = Math.Max(rc, input.Rc);
				if (code != 0 || shared.Quit) return code != 0 ? code : rc;
				}
			return rc;
			}
		// all files form one stream
		using (var input = new SedInput(files.Count == 0 ? ["-"] : files, sep) { Crlf = prog.Crlf })
			{
			int code = SedRun(prog, input, shared.Stdout, shared, noAuto);
			return code != 0 ? code : input.Rc;
			}
		}

	/// <summary>sed's input: the lines of its files in turn, each read when the script needs it. Stdin is read through the
	/// shell's shared reader and never past the line, so what `q` leaves is the next command's (GNU leaves a file's offset
	/// just after the line: `{ sed 1q; head -n 1; } &lt; f` prints lines 1 and 2); `$` peeks a character for the same
	/// reason, and at a file's end opens the next files to see whether any has a line.</summary>
	private sealed class SedInput : IDisposable
		{
		private readonly List<string> _files;
		private readonly char _sep;
		private int _next;
		private TextReader? _r;      // the file being read; stdin is the shell's, never closed here
		private bool _rIsStdin;
		private string _opened = "-";
		/// <summary>The file the last line came from (`F`; "-" for stdin).</summary>
		public string Name { get; private set; } = "-";
		/// <summary>2 once a file could not be read (its message written when it was reached, as GNU).</summary>
		public int Rc { get; private set; }

		public SedInput(List<string> files, char sep) { _files = files; _sep = sep; }
		public SedInput(TextReader r, string name, char sep) { _files = []; _sep = sep; _r = r; _opened = Name = name; }

		/// <summary>Whether a CRLF ends a line (the CR not in the pattern space): off under -z and for a script that names the CR.</summary>
		public bool Crlf { get; init; }

		/// <summary>The next line, and how its separator ended it; false after the last line of the last file.</summary>
		public bool Next(out string line, out SedEnd ended)
			{
			while (_r is not null || Open())
				{
				if (ShellEncoding.ReadRecord(_r!, _sep, out bool sepEnded) is string l)
					{
					// a Windows program's CRLF: the CR is the line's end, not its text, and goes back out with it
					// (DECISIONS 2026-11-05 "RULED: Windows programs' CRLF lines")
					ended = !sepEnded ? SedEnd.None : Crlf && l.Length > 0 && l[^1] == '\r' ? SedEnd.Crlf : SedEnd.Lf;
					line = ended == SedEnd.Crlf ? l[..^1] : l;
					Name = _opened;
					return true;
					}
				Close();
				}
			line = ""; ended = SedEnd.Lf;
			return false;
			}

		/// <summary>No line follows (`$`): nothing is consumed.</summary>
		public bool AtEnd()
			{
			while (_r is not null || Open())
				{
				if (_r!.Peek() >= 0) return false;
				Close();
				}
			return true;
			}

		private bool Open()
			{
			while (_next < _files.Count)
				{
				var f = _files[_next++];
				try
					{
					if (f is "-" or "/dev/stdin")
						{
						// a console's own reader can peek "nothing" while input is still to come: read it through an LfReader
						var stdin = ConsoleMux.In;
						_r = stdin is LfReader or StringReader or HereDocReader ? stdin : new LfReader(stdin);
						_rIsStdin = true;
						}
					else { _r = new LfReader(ShellFile.OpenInput(csPath.Of(f).ForFiles)); _rIsStdin = false; }
					_opened = f;
					return true;
					}
				catch (Exception ex) { Console.Error.WriteLine($"sed: can't read {f}: {IoError(ex)}"); Rc = 2; }
				}
			return false;
			}

		private void Close() { if (!_rIsStdin) _r?.Dispose(); _r = null; }
		public void Dispose() => Close();
		}

	/// <summary>One of sed's outputs. A line whose input had no newline (or NUL) is written without it, and the output owes
	/// it: GNU writes it before the next thing written there, so only the very end of an output lacks it (`printf a |
	/// sed p` is `a\na`).</summary>
	private sealed class SedOut(TextWriter w, char sep)
		{
		public readonly TextWriter W = w;
		private readonly string _sep = sep.ToString();
		private bool _owed;

		/// <summary>-u: each write goes on at once, into a pipe too (`tail -f log | sed -u s/x/y/`), as GNU's unbuffered
		/// output; it was parsed and ignored (found 2026-11-15 beside grep --line-buffered).</summary>
		public bool Unbuffered;

		public void Text(string s)
			{
			if (_owed) { W.Write(_sep); _owed = false; }
			W.Write(s);
			if (Unbuffered) W.Flush();
			}

		public void Line(string s, SedEnd ended)
			{
			if (_owed) { W.Write(_sep); _owed = false; }
			if (ended != SedEnd.None) W.Write(ended == SedEnd.Crlf ? s + "\r" + _sep : s + _sep);
			else { W.Write(s); _owed = true; }
			if (Unbuffered) W.Flush();
			}

		/// <summary>Write the owed newline now.</summary>
		public void Settle() { if (_owed) { W.Write(_sep); _owed = false; } }
		}

	/// <summary>How a line ended: not at all (the end of the input), with its separator, or with a CRLF (a Windows
	/// program's line end, the CR written back with the LF).</summary>
	private enum SedEnd : byte { None, Lf, Crlf }

	/// <summary>The CR a CRLF line puts back when N, G or H joins another line after it with a newline.</summary>
	private static string CrOf(SedEnd e) => e == SedEnd.Crlf ? "\r" : "";

	/// <summary>A script that names the CR itself (`\r`, `\x0d`, `\o015`, `\d013`, or a CR): it sees CRs as data.</summary>
	private static bool SedNamesCr(string s) =>
		s.Contains('\r') || s.Contains("\\r", StringComparison.Ordinal) || s.Contains("\\x0d", StringComparison.OrdinalIgnoreCase)
		|| s.Contains("\\o015", StringComparison.Ordinal) || s.Contains("\\d013", StringComparison.Ordinal);

	/// <summary>An error sed finds while running (GNU's panic): reported as "sed: MESSAGE".</summary>
	private sealed class SedRuntimeException(string message) : Exception(message);

	/// <summary>What lasts across sed's files: stdout, stderr and the `w` files, each opened once (`w /dev/stdout` is the
	/// real stdout under -i too, as GNU: it went into the edited file), and whether `q` ended the run.</summary>
	private sealed class SedShared(char sep) : IDisposable
		{
		public readonly SedOut Stdout = new(Console.Out, sep);
		private SedOut? _stderr;
		private readonly Dictionary<string, SedOut> _files = new(StringComparer.Ordinal);
		public bool Quit;
		private Regex? _lastRe;

		/// <summary>A regex as it runs: an empty one (`//`, null) is the last one used, and every other use makes itself
		/// the last, across files too (GNU's regex_last). With none used yet: GNU's runtime error.</summary>
		public Regex Use(Regex? re) => re is not null ? (_lastRe = re) : _lastRe ?? throw new SedRuntimeException("no previous regular expression");

		public SedOut For(string file)
			{
			if (file == "/dev/stdout") return Stdout;
			if (file == "/dev/stderr") return _stderr ??= new SedOut(Console.Error, sep);
			if (!_files.TryGetValue(file, out var o))
				_files[file] = o = new SedOut(new StreamWriter(csPath.Of(file).ForFiles, false, ShellEncoding.Utf8) { NewLine = "\n", AutoFlush = true }, sep);
			return o;
			}

		public void Dispose() { foreach (var o in _files.Values) o.W.Dispose(); }
		}

	/// <summary>A sed script error found while parsing, at GNU's "char N": the characters read so far.</summary>
	private sealed class SedSyntaxException(string message, int at) : Exception(message)
		{
		public int At { get; } = at;
		}

	private static SedProgram SedCompile(string script, bool ere)
		{
		var prog = new SedProgram();
		var blockStack = new Stack<int>();
		bool anyRe = false;   // a regex compiled before this point of the script: `//` needs one
		int p = 0;
		string s = script;
		void SkipWs() { while (p < s.Length && (s[p] == ' ' || s[p] == '\t')) p++; }
		void SkipSep() { while (p < s.Length && (s[p] == ';' || s[p] == '\n' || s[p] == ' ' || s[p] == '\t')) p++; }
		Exception Bad(string message) => new SedSyntaxException(message, p);   // it said char 0 for every error (2026-10-30)
		SedAddr? ReadAddr()
			{
			if (p >= s.Length) return null;
			char c = s[p];
			if (char.IsDigit(c))
				{
				int n = 0; while (p < s.Length && char.IsDigit(s[p])) n = n * 10 + (s[p++] - '0');
				if (p < s.Length && s[p] == '~') { p++; int step = 0; while (p < s.Length && char.IsDigit(s[p])) step = step * 10 + (s[p++] - '0'); return new SedAddr { Kind = 4, Num = n, Step = step }; }
				return n == 0 ? new SedAddr { Kind = 5 } : new SedAddr { Kind = 1, Num = n };
				}
			if (c == '$') { p++; return new SedAddr { Kind = 2 }; }
			if (c == '/' || c == '\\')
				{
				char delim = '/';
				if (c == '\\') { p++; if (p >= s.Length) throw Bad("unexpected end of script"); delim = s[p]; }
				p++;
				var re = SedConvertEscapes(SedReadDelim(s, ref p, delim), SedText.Regex, Bad);
				bool ic = false, ml = false, modifier = false;
				while (p < s.Length && (s[p] == 'I' || s[p] == 'M')) { if (s[p] == 'I') ic = true; else ml = true; modifier = true; p++; }
				// `//` is the last regex used (null here; SedShared.Use), as GNU; with none before it in the script, or
				// with a modifier, an error. It was Regex(""), which matched every line.
				if (re.Length == 0)
					{
					if (modifier) throw Bad("cannot specify modifiers on empty regexp");
					return anyRe ? new SedAddr { Kind = 3, Re = null } : throw Bad("no previous regular expression");
					}
				anyRe = true;
				return new SedAddr { Kind = 3, Re = new Regex(ere ? EreToNet(re, multiline: ml) : BreToNet(re, ml),
					(ic ? RegexOptions.IgnoreCase : RegexOptions.None) | (ml ? RegexOptions.Multiline : RegexOptions.None)) };
				}
			return null;
			}
		string ReadToEol()
			{
			int start = p;
			while (p < s.Length && s[p] != '\n') p++;
			var t = s[start..p];
			if (p < s.Length) p++;
			return t;
			}
		string ReadText()
			{
			// GNU: `a\` newline text (with \ line continuation), or one-liner `a text`
			SkipWs();
			if (p < s.Length && s[p] == '\\') { p++; SkipWs(); if (p < s.Length && s[p] == '\n') p++; }
			var sb = new StringBuilder();
			bool first = true;
			while (p < s.Length)
				{
				var line = ReadToEol();
				if (first) { line = line.TrimStart(' ', '\t'); first = false; }
				// Every line is unescaped, as GNU (only the last one was), and only an UNESCAPED final backslash continues the
				// text: `a one\\` is "one\" (it was read as continued, an empty line after it; both 2026-11-01)
				int tail = line.Length - line.TrimEnd('\\').Length;
				if (tail % 2 == 1) { sb.Append(SedUnescapeText(SedConvertEscapes(line[..^1], SedText.Text, Bad))).Append('\n'); continue; }
				sb.Append(SedUnescapeText(SedConvertEscapes(line, SedText.Text, Bad)));
				break;
				}
			return sb.ToString();
			}

		while (true)
			{
			SkipSep();
			if (p >= s.Length) break;
			if (s[p] == '#') { ReadToEol(); continue; }
			var cmd = new SedCmd { A1 = ReadAddr() };
			if (cmd.A1 is not null)
				{
				SkipWs();
				if (p < s.Length && s[p] == ',')
					{
					p++; SkipWs();
					if (p < s.Length && s[p] == '+') { p++; int n = 0; while (p < s.Length && char.IsDigit(s[p])) n = n * 10 + (s[p++] - '0'); cmd.A2 = new SedAddr { Kind = 1, Num = n }; cmd.A2Plus = true; }
					else if (p < s.Length && s[p] == '~') { p++; int n = 0; while (p < s.Length && char.IsDigit(s[p])) n = n * 10 + (s[p++] - '0'); cmd.A2 = new SedAddr { Kind = 1, Num = n }; cmd.A2Tilde = true; }
					else cmd.A2 = ReadAddr() ?? throw Bad("unexpected `,'");
					}
				}
			SkipWs();
			while (p < s.Length && s[p] == '!') { cmd.Negate = !cmd.Negate; p++; SkipWs(); }
			if (p >= s.Length) throw Bad("missing command");
			char c = s[p++];
			cmd.Cmd = c;
			switch (c)
				{
				case '{': blockStack.Push(prog.Cmds.Count); break;
				case '}':
					{
					if (blockStack.Count == 0) throw Bad("unexpected `}'");
					int open = blockStack.Pop();
					prog.Cmds[open].JumpTo = prog.Cmds.Count;   // index of this '}' command
					break;
					}
				case 's':
					{
					if (p >= s.Length) throw Bad("unterminated `s' command");
					char delim = s[p++];
					string pat = SedReadDelim(s, ref p, delim);
					cmd.SRepl = SedConvertEscapes(SedReadDelim(s, ref p, delim, regex: false), SedText.Replacement, Bad);
					bool ic = false, multiline = false, exec = false;
					// GNU skips blanks among the flags (`s/a/b/ p` is p) and refuses an unknown one where it stands. A blank
					// ended them, so the rest was read as more commands: `s#..#..#31 exclusion` ran `e` (2026-10-30)
					while (p < s.Length && s[p] is not (';' or '\n' or '}' or '#'))
						{
						char f = s[p++];
						if (f is ' ' or '\t') continue;
						if (f == 'g') cmd.SGlobal = true;
						else if (f == 'p') cmd.SPrint = true;
						else if (f == 'i' || f == 'I') ic = true;
						else if (f == 'm' || f == 'M') multiline = true;
						else if (f == 'w') { SkipWs(); cmd.SWriteFile = ReadToEol().Trim(); }
						else if (f == 'e') exec = true;
						else if (char.IsDigit(f)) cmd.SNth = cmd.SNth * 10 + (f - '0');
						else throw Bad($"unknown option to `s'");
						}
					// only a command that is otherwise valid goes elsewhere for `e`
					cmd.SExec = exec;
					var opts = (ic ? RegexOptions.IgnoreCase : RegexOptions.None) | (multiline ? RegexOptions.Multiline : RegexOptions.None);
					// `s//x/`: the last regex used (null here), as GNU; it was refused always (2026-10-28)
					if (pat.Length == 0)
						{
						if (ic || multiline) throw Bad("cannot specify modifiers on empty regexp");
						if (!anyRe) throw Bad("no previous regular expression");
						cmd.SRe = null;
						}
					else
						{
						pat = SedConvertEscapes(pat, SedText.Regex, Bad);   // after the flags: GNU's error position
						cmd.SRe = new Regex(ere ? EreToNet(pat, multiline: multiline) : BreToNet(pat, multiline), opts); anyRe = true;
						}
					break;
					}
				case 'y':
					{
					char delim = s[p++];
					cmd.YFrom = SedUnescapeText(SedConvertEscapes(SedReadDelim(s, ref p, delim, regex: false), SedText.Text, Bad));
					cmd.YTo = SedUnescapeText(SedConvertEscapes(SedReadDelim(s, ref p, delim, regex: false), SedText.Text, Bad));
					if (cmd.YFrom.Length != cmd.YTo.Length) throw Bad("strings for `y' command are different lengths");
					break;
					}
				case 'a': case 'i': case 'c': cmd.Text = ReadText(); break;
				case ':':
					{
					SkipWs();
					var label = ReadToEol().Trim();
					int semi = label.IndexOf(';');
					if (semi >= 0) { p -= label.Length - semi; label = label[..semi]; }
					if (label.Length == 0) throw Bad("\":\" lacks a label");
					prog.Labels[label] = prog.Cmds.Count;
					break;
					}
				case 'b': case 't': case 'T':
					{
					SkipWs();
					var sb = new StringBuilder();
					while (p < s.Length && s[p] is not (';' or '\n' or '}')) sb.Append(s[p++]);
					cmd.Text = sb.ToString().Trim();
					break;
					}
				case 'r': case 'w': case 'R': case 'W':
					SkipWs(); cmd.Text = ReadToEol().Trim();
					if (c == 'R' || c == 'W') throw new UnsupportedOptionException("sed", c.ToString(), "not implemented");
					break;
				case 'q': case 'Q': case 'l': case 'L':
					{
					SkipWs();
					int n = 0; bool any = false;
					while (p < s.Length && char.IsDigit(s[p])) { n = n * 10 + (s[p++] - '0'); any = true; }
					cmd.QCode = any ? n : c == 'l' ? -1 : 0;   // `l` with no width takes the program's (`l 0`: never wrap)
					break;
					}
				case 'd': case 'D': case 'p': case 'P': case 'n': case 'N': case '=': case 'h': case 'H': case 'g': case 'G': case 'x': case 'z': case 'F':
					break;
				case 'e': SkipWs(); cmd.Text = ReadToEol().Trim(); break;   // GNU: the command runs to the end of the line
				default: throw Bad($"unknown command: `{c}'");
				}
			prog.Cmds.Add(cmd);
			}
		if (blockStack.Count > 0) throw new Exception("unmatched `{'");
		foreach (var c in prog.Cmds)
			if (c.Cmd is 'b' or 't' or 'T' && c.Text.Length > 0)
				c.JumpTo = prog.Labels.TryGetValue(c.Text, out var idx) ? idx : throw new Exception($"can't find label for jump to `{c.Text}'");
		return prog;
		}

	/// <summary>Which of sed's texts <see cref="SedConvertEscapes"/> reads: they differ only in what a produced `&amp;` or
	/// `\` means.</summary>
	private enum SedText { Regex, Replacement, Text }

	/// <summary>GNU sed's escapes, converted before the text is parsed, as GNU does: `\a` `\f` `\v`; `\cX` (toupper(X)
	/// xor 0x40; `\c\\` is 0x1C, `\c` then another escape is an error, `\c` at the end is `\`); `\dNNN` `\oNNN` (up to 3
	/// digits) and `\xHH` (up to 2), the value mod 256, a byte above 0x7F as the shell carries one; no digits is the letter
	/// itself (a bare `\d` in a regex is "d", not a digit). In a REGEX the produced character is raw (`\x2e` is any
	/// character: GNU's manual, "Escaping Precedence"); in the REPLACEMENT a produced `&amp;` or `\` is literal; in y's
	/// strings and a/i/c TEXT a produced `\` is literal. An escaped backslash stays a pair, and every other escape is left
	/// for the next reader. Until 2026-11-01 none of `\c` `\d` `\o` `\x` was converted: `s/-/\x27/` wrote "x27"
	/// (c-parser-ac), y with `\x` failed, and a regex handed them to .NET (`\d` its digit class).</summary>
	private static string SedConvertEscapes(string t, SedText kind, Func<string, Exception> bad)
		{
		if (!t.Contains('\\')) return t;
		var sb = new StringBuilder(t.Length);
		bool carried = false;
		for (int i = 0; i < t.Length; i++)
			{
			char c = t[i];
			if (c != '\\' || i + 1 == t.Length) { sb.Append(c); continue; }
			char n = t[i + 1];
			int v;
			switch (n)
				{
				case 'a': v = 7; i++; break;
				case 'f': v = 12; i++; break;
				case 'v': v = 11; i++; break;
				case 'c':
					{
					if (i + 2 == t.Length) { v = '\\'; i++; break; }
					char x = t[i + 2];
					if (x == '\\')
						{
						if (i + 3 == t.Length || t[i + 3] != '\\') throw bad("recursive escaping after \\c not allowed");
						v = 0x1C; i += 3; break;
						}
					v = (x is >= 'a' and <= 'z' ? x - 32 : x) ^ 0x40; i += 2; break;
					}
				case 'd': case 'o': case 'x':
					{
					int radix = n == 'd' ? 10 : n == 'o' ? 8 : 16, max = n == 'x' ? 2 : 3, k = 0;
					v = 0;
					while (k < max && i + 2 + k < t.Length && SedDigit(t[i + 2 + k]) < radix) { v = v * radix + SedDigit(t[i + 2 + k]); k++; }
					v = k == 0 ? n : v & 0xFF;
					i += 1 + k;
					break;
					}
				default: sb.Append(c).Append(n); i++; continue;
				}
			char ch = ShellEncoding.ByteChar(v);
			carried |= ShellEncoding.IsByteChar(ch);
			if (ch == '\\' && kind != SedText.Regex || ch == '&' && kind == SedText.Replacement) sb.Append('\\');
			sb.Append(ch);
			}
		var r = sb.ToString();
		// a produced backslash at the end of a regex escapes nothing: GNU's message, not .NET's
		if (kind == SedText.Regex && (r.Length - r.TrimEnd('\\').Length) % 2 == 1) throw bad("Trailing backslash");
		return carried ? ShellEncoding.Canonical(r) : r;
		}

	private static int SedDigit(char c) =>
		c is >= '0' and <= '9' ? c - '0' : c is >= 'a' and <= 'f' ? c - 'a' + 10 : c is >= 'A' and <= 'F' ? c - 'A' + 10 : 99;

	private static string SedUnescapeText(string t)
		{
		var sb = new StringBuilder();
		for (int i = 0; i < t.Length; i++)
			{
			if (t[i] == '\\' && i + 1 < t.Length) { sb.Append(t[i + 1] switch { 'n' => '\n', 't' => '\t', 'r' => '\r', 'a' => '\a', 'f' => '\f', 'v' => '\v', var x => x }); i++; }
			else sb.Append(t[i]);
			}
		return sb.ToString();
		}

	// Read up to (and consume) the next unescaped delim; \<delim> becomes a literal delim,
	// \n stays as a newline escape for the regex, other backslash escapes are preserved.
	// Only a REGEX has bracket expressions: the replacement and y's two parts are text, where `[` is a character
	// (`s/^/[/;s/$/]/` read `[/;s/$/]` as one bracket expression, and two -e scripts ran together: 2026-10-19).
	private static string SedReadDelim(string s, ref int p, char delim, bool regex = true)
		{
		var sb = new StringBuilder();
		while (p < s.Length && s[p] != delim)
			{
			if (s[p] == '\\' && p + 1 < s.Length)
				{
				if (s[p + 1] == delim) { sb.Append(delim == '&' || delim == '\\' ? "\\" + delim : delim.ToString()); p += 2; continue; }
				if (s[p + 1] == '\n') { sb.Append('\n'); p += 2; continue; }
				sb.Append(s[p]).Append(s[p + 1]); p += 2; continue;
				}
			if (regex && s[p] == '[' && delim != '[')
				{
				// a bracket expression may contain the delimiter: copy it whole
				int close = s.IndexOf(']', p + 1);
				if (close > 0 && s[p + 1] == ']') close = s.IndexOf(']', p + 2);
				if (close > 0) { sb.Append(s, p, close - p + 1); p = close + 1; continue; }
				}
			sb.Append(s[p]); p++;
			}
		if (p >= s.Length) throw new Exception($"unterminated `s' command");
		p++;
		return sb.ToString();
		}

	private int SedRun(SedProgram prog, SedInput input, SedOut output, SedShared shared, bool noAuto)
		{
		// The pattern space and the hold space each know whether their line's newline (or NUL) was there, as GNU: x swaps
		// them, h and g copy one, G and H give the target the appended one's, n and N the new line's; the hold space
		// starts with one. A line without it goes out without it (SedOut owes it). Until 2026-10-12 a newline was always
		// added (`sed -i` changed a file that ended without one); until 2026-10-27 only "the last line of the stream" went
		// without, so `x`, `g` and `G` there, and a last file that was empty, came out unlike GNU.
		foreach (var c in prog.Cmds) { c.InRange = false; }
		string hold = "";
		SedEnd holdEnded = SedEnd.Lf, psEnded = SedEnd.Lf;
		int lineNo = 0;
		string? restart = null;      // D: what is left of the pattern space, for a cycle that reads nothing
		var appendQueue = new List<string>();
		while (true)
			{
			string ps;
			if (restart is not null) { ps = restart; restart = null; }
			else if (input.Next(out ps, out psEnded)) lineNo++;
			else break;
			bool autoprint = !noAuto;
			bool substituted = false;
			appendQueue.Clear();
			int pc = 0;
			bool deleted = false;
			while (pc < prog.Cmds.Count)
				{
				ConsoleMux.Tick();   // a branch loop (`:a;ba`) runs here forever: `timeout` and Ctrl+C stop it (2026-12-01)
				var cmd = prog.Cmds[pc];
				bool selected = SedSelect(cmd, lineNo, input, ps, shared);
				if (cmd.Negate) selected = !selected;
				if (cmd.Cmd == '}') { pc++; continue; }
				if (!selected)
					{
					pc = cmd.Cmd == '{' ? cmd.JumpTo + 1 : pc + 1;
					continue;
					}
				switch (cmd.Cmd)
					{
					case '{': pc++; continue;
					case 'd': deleted = true; break;
					case 'D':
						{
						int nl = ps.IndexOf('\n');
						if (nl < 0) { deleted = true; break; }
						// like d, no autoprint (the append queue is still flushed); the rest restarts the cycle
						restart = ps[(nl + 1)..];
						deleted = true;
						break;
						}
					case 'p': output.Line(ps, psEnded); pc++; continue;
					case 'P': { int nl = ps.IndexOf('\n'); if (nl < 0) output.Line(ps, psEnded); else output.Line(ps[..nl], SedEnd.Lf); pc++; continue; }
					case 'n':
						{
						if (!noAuto) output.Line(ps, psEnded);
						if (!input.Next(out var next, out var nextEnded)) { autoprint = false; deleted = true; break; }
						ps = next; psEnded = nextEnded; lineNo++;
						pc++; continue;
						}
					case 'N':
						{
						if (!input.Next(out var next, out var nextEnded)) { if (!noAuto) output.Line(ps, psEnded); autoprint = false; deleted = true; break; }
						ps = ps + CrOf(psEnded) + "\n" + next; psEnded = nextEnded; lineNo++;   // a CRLF line keeps its CR inside
						pc++; continue;
						}
					case 's':
						{
						var (res, changed) = SedSub(cmd, ps, shared.Use(cmd.SRe));
						ps = res;
						if (changed)
							{
							substituted = true;
							if (cmd.SExec) ps = SedExec(ps);   // s///e: the result run, the output replacing it (before p and w: GNU's "ep")
							if (cmd.SPrint) output.Line(ps, psEnded);
							if (cmd.SWriteFile is not null) shared.For(cmd.SWriteFile).Line(ps, psEnded);
							}
						pc++; continue;
						}
					case 'y':
						{
						var sb = new StringBuilder(ps.Length);
						foreach (var ch in ps) { int k = cmd.YFrom.IndexOf(ch); sb.Append(k >= 0 ? cmd.YTo[k] : ch); }
						ps = sb.ToString(); pc++; continue;
						}
					case 'a': appendQueue.Add(cmd.Text + "\n"); pc++; continue;
					case 'i': output.Text(cmd.Text + "\n"); pc++; continue;
					case 'c':
						{
						// with a range, print the text once at the end of the range
						bool endOfRange = cmd.A2 is null || !cmd.InRange || cmd.Negate;
						if (endOfRange) output.Text(cmd.Text + "\n");
						deleted = true; break;
						}
					case '=': output.Text(lineNo + "\n"); pc++; continue;
					case 'l': output.Text(SedVisible(ps, cmd.QCode >= 0 ? cmd.QCode : prog.LineLength) + "\n"); pc++; continue;
					case 'h': hold = ps; holdEnded = psEnded; pc++; continue;
					case 'H': hold = hold + CrOf(holdEnded) + "\n" + ps; holdEnded = psEnded; pc++; continue;
					case 'g': ps = hold; psEnded = holdEnded; pc++; continue;
					case 'G': ps = ps + CrOf(psEnded) + "\n" + hold; psEnded = holdEnded; pc++; continue;
					case 'x': (ps, hold) = (hold, ps); (psEnded, holdEnded) = (holdEnded, psEnded); pc++; continue;
					case 'z': ps = ""; pc++; continue;
					case 'F': output.Text(input.Name + "\n"); pc++; continue;
					// e COMMAND: its output first, as GNU's; e alone: the pattern space run, the output replacing it (bugs list 21)
					case 'e': if (cmd.Text.Length > 0) output.Text(_eval.RunChildCapturing(cmd.Text)); else ps = SedExec(ps); pc++; continue;
					case 'r':
						{
						try { appendQueue.Add(ShellEncoding.ReadAllText(csPath.Of(cmd.Text).ForFiles)); } catch { }
						pc++; continue;
						}
					case 'w': shared.For(cmd.Text).Line(ps, psEnded); pc++; continue;
					case 'b': pc = cmd.Text.Length == 0 ? prog.Cmds.Count : cmd.JumpTo; continue;
					case 't': if (substituted) { substituted = false; pc = cmd.Text.Length == 0 ? prog.Cmds.Count : cmd.JumpTo; } else pc++; continue;
					case 'T': if (!substituted) { pc = cmd.Text.Length == 0 ? prog.Cmds.Count : cmd.JumpTo; } else { substituted = false; pc++; } continue;
					case 'q':
						{
						if (autoprint) output.Line(ps, psEnded);
						foreach (var a in appendQueue) output.Text(a);
						output.Settle();   // GNU: q writes an owed newline (`printf a | sed 1q` is `a\n`); Q does not
						shared.Quit = true;
						return cmd.QCode;
						}
					case 'Q': shared.Quit = true; return cmd.QCode;
					default: pc++; continue;
					}
				break;   // reached only via d/D/c/n-at-eof
				}
			if (!deleted && autoprint) output.Line(ps, psEnded);
			foreach (var a in appendQueue) output.Text(a);
			}
		return 0;
		}

	private static bool SedSelect(SedCmd cmd, int lineNo, SedInput input, string ps, SedShared shared)
		{
		if (cmd.A1 is null) return true;
		bool M(SedAddr a) => a.Kind switch
			{
			1 => lineNo == a.Num,
			2 => input.AtEnd(),
			3 => shared.Use(a.Re).IsMatch(ps),
			4 => a.Step <= 0 ? lineNo == a.Num : lineNo >= a.Num && (lineNo - a.Num) % a.Step == 0,
			5 => false,
			_ => true,
			};
		if (cmd.A2 is null) return M(cmd.A1);
		if (!cmd.InRange)
			{
			// `0,/re/`: the range is open from the very first line and can start only there;
			// it must NOT re-open on every later line once it has closed (until 2026-09-08 it
			// did, turning "patch the first occurrence" into a silent global rewrite).
			bool start = cmd.A1.Kind == 5 ? lineNo == 1 : M(cmd.A1);
			if (!start) return false;
			// range starts; compute end
			if (cmd.A2Plus) { cmd.RangeEndLine = lineNo + cmd.A2.Num; cmd.InRange = cmd.A2.Num > 0; return true; }
			if (cmd.A2Tilde) { int n = cmd.A2.Num; cmd.RangeEndLine = n <= 0 ? lineNo : (lineNo % n == 0 ? lineNo : (lineNo / n + 1) * n); cmd.InRange = cmd.RangeEndLine > lineNo; return true; }
			if (cmd.A2.Kind == 1) { cmd.RangeEndLine = cmd.A2.Num; cmd.InRange = cmd.A2.Num > lineNo; return true; }
			if (cmd.A2.Kind == 2) { cmd.InRange = !input.AtEnd(); return true; }
			if (cmd.A2.Kind == 3)
				{
				// 0,/re/ lets the end match the very first line; addr1,/re/ starts checking on the next line
				if (cmd.A1.Kind == 5 && shared.Use(cmd.A2.Re).IsMatch(ps)) { cmd.InRange = false; return true; }
				cmd.InRange = true; return true;
				}
			cmd.InRange = true; return true;
			}
		// inside a range: does this line end it?
		if (cmd.A2Plus || cmd.A2Tilde || cmd.A2.Kind == 1) { if (lineNo >= cmd.RangeEndLine) cmd.InRange = false; return true; }
		if (cmd.A2.Kind == 2) { if (input.AtEnd()) cmd.InRange = false; return true; }
		if (cmd.A2.Kind == 3) { if (shared.Use(cmd.A2.Re).IsMatch(ps)) cmd.InRange = false; return true; }
		return true;
		}

	/// <summary>GNU sed's `l` (4.8, checked 2026-10-30): each byte as it is, `\\` and the C escapes, any other
	/// non-printable or non-ASCII byte as \ooo; the output wrapped so that no line holds more than
	/// <paramref name="width"/> - 1 of it, each ending in `\`, an escape never split (with width 1 the first line is a
	/// lone `\`, as GNU's); width 0 never wraps; `$` at the end. It never wrapped, and took a character at a time (each
	/// half of a 4-byte character encoded alone).</summary>
	private static string SedVisible(string s, int width)
		{
		var sb = new StringBuilder();
		int col = 0;
		foreach (var b in ShellEncoding.Utf8.GetBytes(s))
			{
			string item = b switch
				{
				(byte)'\\' => "\\\\", 7 => "\\a", 8 => "\\b", 12 => "\\f", 10 => "\\n", 13 => "\\r", 9 => "\\t", 11 => "\\v",
				< 32 or > 126 => "\\" + Convert.ToString(b, 8).PadLeft(3, '0'),
				_ => ((char)b).ToString(),
				};
			if (width > 0 && col + item.Length > width - 1) { sb.Append("\\\n"); col = 0; }
			sb.Append(item); col += item.Length;
			}
		return sb.Append('$').ToString();
		}

	private static (string result, bool changed) SedSub(SedCmd cmd, string input, Regex re)
		{
		var matches = re.Matches(input);
		if (matches.Count == 0) return (input, false);
		int target = cmd.SNth == 0 ? 1 : cmd.SNth;
		var sb = new StringBuilder();
		int last = 0, idx = 0; bool changed = false;
		foreach (Match mt in matches)
			{
			idx++;
			bool doRepl = cmd.SGlobal ? idx >= target : idx == target;
			sb.Append(input, last, mt.Index - last);
			if (doRepl) { sb.Append(SedExpand(cmd.SRepl, mt)); changed = true; }
			else sb.Append(mt.Value);
			last = mt.Index + mt.Length;
			if (!cmd.SGlobal && doRepl) break;
			}
		sb.Append(input, last, input.Length - last);
		return (sb.ToString(), changed);
		}

	/// <summary>Expand a sed replacement: & = whole match, \1..\9 = groups, \n \t literals,
	/// \L \U (until \E) and \l \u (next char) case conversion (GNU).</summary>
	private static string SedExpand(string repl, Match m)
		{
		var sb = new StringBuilder();
		int caseMode = 0;      // 0 none, 1 lower, 2 upper
		int oneShot = 0;       // 0 none, 1 lower next, 2 upper next
		void Put(string text)
			{
			foreach (var ch in text)
				{
				char c = ch;
				if (oneShot == 1) { c = char.ToLowerInvariant(c); oneShot = 0; }
				else if (oneShot == 2) { c = char.ToUpperInvariant(c); oneShot = 0; }
				else if (caseMode == 1) c = char.ToLowerInvariant(c);
				else if (caseMode == 2) c = char.ToUpperInvariant(c);
				sb.Append(c);
				}
			}
		for (int i = 0; i < repl.Length; i++)
			{
			char c = repl[i];
			if (c == '&') { Put(m.Value); continue; }
			if (c == '\\' && i + 1 < repl.Length)
				{
				char n = repl[++i];
				if (char.IsDigit(n)) { int g = n - '0'; if (g < m.Groups.Count) Put(m.Groups[g].Value); continue; }
				switch (n)
					{
					case 'n': sb.Append('\n'); break;
					case 't': sb.Append('\t'); break;
					case 'r': sb.Append('\r'); break;
					case 'L': caseMode = 1; break;
					case 'U': caseMode = 2; break;
					case 'E': caseMode = 0; break;
					case 'l': oneShot = 1; break;
					case 'u': oneShot = 2; break;
					default: sb.Append(n); break;
					}
				continue;
				}
			Put(c.ToString());
			}
		return sb.ToString();
		}
	}
