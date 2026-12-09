using Bash.Parser;

namespace Bash.Evaluator;

/// <summary>
/// Expands a <see cref="Word"/> to a string or list of fields.
/// Phase 4: adds tilde expansion, glob expansion, brace expansion,
/// AnsiCQuoted and HeredocBody parts.
/// </summary>
public sealed class WordExpander(ShellEnvironment env, Evaluator eval)
	{
	private readonly ShellEnvironment _env = env;
	private readonly Evaluator _eval = eval;

	/// <summary>Exit status of the most recent `$( )` / backtick substitution, or null when
	/// none has run since <see cref="ResetSubstStatus"/>. A bare assignment `x=$(cmd)`
	/// reports this as its own status, as bash does.</summary>
	public int? LastSubstStatus { get; private set; }
	public void ResetSubstStatus() => LastSubstStatus = null;

	// ── public API ────────────────────────────────────────────────────────────

	/// <summary>Expand a word to a single string (no word-splitting or globbing).</summary>
	public string ExpandToString(Word word) => ShellEncoding.Canonical(
		string.Concat(word.Parts.Select(ExpandPart)));   // carried bytes that spell a character become it

	/// <summary>Expand a word to a single string then translate it as a filesystem path.</summary>
	public string ExpandToPath(Word word) =>
		csPath.Of(ExpandToString(word)).ForFiles;

	/// <summary>
	/// Expand a word to a list of fields:
	///   1. Tilde expansion on leading ~
	///   2. Parameter/command/arithmetic expansion
	///   3. Word splitting on IFS (unquoted expansions only)
	///   4. Brace expansion
	///   5. Glob expansion
	/// Returns at least one element.
	/// </summary>
	public List<string> ExpandToFields(Word word)
		{
		// Fast path: a single literal with no brace/glob metacharacters expands to
		// itself as one field. Literals are never word-split, so this is exact — and
		// it skips the StringBuilder + field-builder allocation for the most common
		// argument shape (keywords, numbers, `]`, plain command/arg words).
		if (word.Parts is [LiteralPart lit] && !HasBraceOrGlob(lit.Value))
			return [lit.Value];

		// IFS unset splits on space, tab and newline; IFS set to "" does not split at all (it was
		// taken as unset until 2026-10-12, so `IFS=; for f in $p` still split a path at its spaces)
		var ifs = _env.Get("IFS");
		bool ifsSet = ifs.Length > 0 || _env.IsSet("IFS");   // one lookup unless IFS is empty or unset
		if (!ifsSet) ifs = " \t\n";
		string StarSep() => ifsSet ? (ifs.Length > 0 ? ifs[..1] : "") : " ";   // $*'s joiner, only when needed

		// Fast path: a single bare $var / ${simple} (not $@/$*) under default IFS that
		// needs neither word-splitting nor glob/brace expansion → its value as one
		// field, or zero fields if empty/unset. Skips StringBuilder + field-builder.
		if (word.Parts is [BraceExpansionPart bp] && bp.Raw is not ("@" or "*")
		    && IsSimpleParam(bp.Raw) && (ifs == " \t\n"))
			{
			var val = GetChecked(bp.Raw);
			if (val.Length == 0) return [];
			if (!HasBraceOrGlob(val) && !HasWhitespace(val)) return [val];
			}

		var fields    = new List<string>();
		var fieldGlob = new List<bool>();   // per field: has an UNQUOTED brace/glob metachar?
		var current   = new System.Text.StringBuilder();
		bool open     = false;   // current holds pending content to be flushed as a field
		bool curGlob  = false;   // current field has an unquoted metachar

		bool wsEnded = false;    // the last delimiter was IFS white space that ended a field
		// where the current field holds characters brace/glob expansion must take as plain (Glob.Markable): a quoted span
		// (all of them) or an unquoted expansion's brace character (bash brace-expands only literal text). Marked only if
		// the field goes on to brace/glob expansion, at Flush (2026-11-07: `{x\,y,z}` gave x y z; bash x,y z)
		List<(int Start, int Length, bool All)>? inert = null;
		int opWordDepth = 0;     // inside ${x:-word}: its literal text is no brace expansion either
		void Flush()
			{
			var text = current.ToString();
			if (curGlob && inert is { Count: > 0 }) text = MarkInert(text, inert);
			fields.Add(text); fieldGlob.Add(curGlob); current.Clear(); open = false; curGlob = false; inert?.Clear();
			}
		void NoteQuoted(string text)
			{
			if (text.AsSpan().IndexOfAny(Glob.MarkableChars) >= 0) (inert ??= []).Add((current.Length, text.Length, true));
			}

		// split: false for LITERAL text, which bash never field-splits (only expansion results);
		// it stays glob/brace-eligible. Until 2026-10-08 literal text was split like an expansion
		// whenever the word missed the single-literal fast path, so `a\ b/x*` became `a` + `b/x*`.
		// Field splitting is POSIX's (2.6.5), as bash: IFS white space (space, tab, newline in IFS)
		// runs together and is dropped at the ends; any other IFS character ends a field, an empty one
		// too, taking adjacent IFS white space with it: IFS=, makes `a,,b` three fields and `,a,` two
		// (`` and `a`). Until 2026-10-12 every IFS character acted as white space, losing those.
		// expansion: the text is an expansion's result, not the word's literal text: its { } , . are no brace expansion
		void AppendText(string text, bool quoted, bool split = true, bool expansion = true)
			{
			if (quoted)
				{ NoteQuoted(text); current.Append(text); open = true; wsEnded = false; }   // quoted: never glob/brace-eligible
			else
				{
				foreach (char c in text)
					{
					if (split && ifs.Contains(c))
						{
						if (c is ' ' or '\t' or '\n') { if (open) { Flush(); wsEnded = true; } }
						else if (wsEnded) wsEnded = false;   // `a , b`: the white space already ended `a`
						else Flush();                        // ends the field, an empty one too
						}
					else
						{
						if (expansion && c is '{' or '}' or ',' or '.') (inert ??= []).Add((current.Length, 1, false));
						else if (c is '{' or '}' or '*' or '?' or '[') curGlob = true;
						current.Append(c); open = true; wsEnded = false;
						}
					}
				}
			}

		// Append an array @/* expansion. Quoted @ yields one field per element (first joins the
		// pending field, last stays open for trailing text); quoted * joins the elements with IFS's
		// first character (nothing when IFS is empty). Unquoted, both are joined with that character
		// and split like any other unquoted expansion (bash: IFS=, makes `"a,b" "" c` four fields);
		// with IFS empty there is no splitting and each non-empty element is a field of its own.
		// Until 2026-10-12 unquoted forms were joined with a space whatever IFS held.
		void AppendArray(List<string> elems, bool star, bool quoted)
			{
			if (elems.Count == 0) return;
			if (quoted && star)
				{ AppendText(string.Join(StarSep(), elems), true); return; }
			if (!quoted)
				{
				if (ifs.Length > 0) { AppendText(string.Join(StarSep(), elems), false); return; }
				for (int i = 0; i < elems.Count; i++)
					{
					if (i > 0 && open) Flush();
					AppendText(elems[i], false, split: false);
					}
				return;
				}
			NoteQuoted(elems[0]); current.Append(elems[0]); open = true; wsEnded = false;
			for (int i = 1; i < elems.Count; i++)
				{
				Flush();
				NoteQuoted(elems[i]); current.Append(elems[i]); open = true;
				}
			}

		void Process(WordPart part, bool quoted)
			{
			switch (part)
				{
				case DoubleQuotedPart d:
					// An empty "" anchors one empty field; otherwise descend with
					// quoting on (a quoted empty-array part still contributes nothing).
					if (d.Parts.Count == 0) AppendText("", true);
					else foreach (var sub in d.Parts) Process(sub, true);
					break;
				// "$@"/"$*" (and ${@}/${*}) split like an array: one field per
				// positional parameter for @, single IFS-joined field for quoted *.
				case VarExpansionPart { Name: "@" or "*" } vp:
					AppendArray(_env.GetPositionals(), vp.Name == "*", quoted);
					break;
				case BraceExpansionPart { Raw: "@" or "*" } bp:
					AppendArray(_env.GetPositionals(), bp.Raw == "*", quoted);
					break;
				// "${@:2}" / "${a[@]:1:2}": one field per element, as "$@" (git-b3, 2026-11-09: "${@:2}" was ONE word)
				case BraceExpansionPart b when SliceElements(b.Raw, out bool sliceStar) is { } slice:
					AppendArray(slice, sliceStar, quoted);
					break;
				case BraceExpansionPart b when TryArrayExpansion(b.Raw, out var elems, out bool star):
					AppendArray(elems, star, quoted);
					break;
				case BraceExpansionPart b when TryOperatorWord(b.Raw, out var opWord, out var opValue):
					if (opWord is not null) ProcessOperatorWord(opWord, quoted);
					else AppendText(opValue!, quoted);
					break;
				case LiteralPart l:
					AppendText(l.Value, quoted, split: false, expansion: opWordDepth > 0);
					break;
				case TildePart t:
					// POSIX: the home directory is not split or globbed (a home with a space);
					// the rest of the word is literal text
					AppendText(TildeHome(), true);
					AppendText(t.Suffix, quoted, split: false, expansion: opWordDepth > 0);
					break;
				default:
					// Single-quoted, ANSI-C, and heredoc parts are inherently quoted
					// regardless of surrounding context — never word-split them.
					bool outerDq = _inDoubleQuotes;
					_inDoubleQuotes = quoted;   // for a ${x:=word} inside "…"
					string text;
					try { text = ExpandPart(part); }
					finally { _inDoubleQuotes = outerDq; }
					AppendText(text,
						quoted || part is SingleQuotedPart or AnsiCQuotedPart or HeredocBodyPart or AssignmentArgPart);
					break;
				}
			}

		// The word of ${x:-word} / ${x:+word} is expanded in the ${ }'s own context, as bash does.
		// Inside "…" it reads as double-quoted text: its own `"` only toggle quoting, and `'`, `\ `
		// and `~` are literal. Unquoted, its blanks separate fields (per IFS, like any expansion
		// result) and its quoted parts stay quoted: ${v:+-o "$w"} is two fields, the second whole.
		// Until 2026-10-08 the word was expanded alone and joined with single spaces, so
		// "${v:+$v }" lost its trailing space and ${u:-a "b c"} gave three fields.
		void ProcessOperatorWord(string text, bool quoted)
			{
			if (quoted)
				{
				var dqParts = Parser.Parser.ParseDoubleQuotedText(RemoveTopLevelDoubleQuotes(text));
				AppendText("", true);   // a quoted empty word still anchors its field
				foreach (var p in dqParts) Process(p, true);
				return;
				}
			foreach (var (segment, blank) in SplitAtBlanks(text))
				{
				if (blank) { AppendText(segment, false); continue; }
				List<Word> segWords;
				try { segWords = Parser.Parser.ParseWords(segment); }
				catch (Exception ex) when (ex is Lexer.LexException or Parser.ParseException) { AppendText(segment, false); continue; }
				opWordDepth++;
				try
					{
					foreach (var w in segWords)
						foreach (var p in w.Parts) Process(p, false);
					}
				finally { opWordDepth--; }
				}
			}

		foreach (var p in word.Parts) Process(p, false);
		if (open) Flush();

		// A word that expanded to nothing (unquoted empty/unset, or an empty
		// "${arr[@]}") yields zero fields — callers SelectMany over the result,
		// so `for x in "${empty[@]}"` correctly iterates zero times. An explicit
		// empty string ("" / '') is anchored above and survives as one field.
		if (fields.Count == 0) return [];

		// bytes that spell a UTF-8 character become it (`$'\xc3\xa9'` is é), before globbing
		for (int k = 0; k < fields.Count; k++) fields[k] = ShellEncoding.Canonical(fields[k]);

		// Steps 4 & 5: brace then glob — ONLY on fields with an unquoted metachar.
		// Quoted text (echo '*', echo "{a,b}") is literal. Fields without a metachar
		// (the common case) pass straight through with no allocation.
		if (!fieldGlob.Contains(true)) return fields;

		var braced = new List<string>(); var bracedGlob = new List<bool>();
		for (int k = 0; k < fields.Count; k++)
			{
			if (fieldGlob[k] && fields[k].Contains('{'))
				foreach (var e in ExpandBraces(fields[k])) { braced.Add(e); bracedGlob.Add(true); }
			else { braced.Add(fields[k]); bracedGlob.Add(fieldGlob[k]); }
			}

		var result = new List<string>();
		for (int k = 0; k < braced.Count; k++)
			{
			if (bracedGlob[k] && ContainsGlob(braced[k]) && !_eval.Options.NoGlob) result.AddRange(GlobExpand(braced[k]));
			else result.Add(braced[k]);
			}
		for (int k = 0; k < result.Count; k++) result[k] = Glob.Unmark(result[k]);   // the marks Flush made, gone
		return result;
		}

	/// <summary>The field with each inert character (a quoted span's <see cref="Glob.Markable"/> characters, an
	/// expansion's brace characters) replaced by its mark, for brace and glob expansion to take as plain.</summary>
	private static string MarkInert(string text, List<(int Start, int Length, bool All)> inert)
		{
		var chars = text.ToCharArray();
		foreach (var (start, length, all) in inert)
			for (int i = start; i < start + length && i < chars.Length; i++)
				{
				int m = Glob.Markable.IndexOf(chars[i]);
				if (m >= 0 && (all || m < Glob.BraceMarkable)) chars[i] = (char)(Glob.FirstMark + m);
				}
		return new string(chars);
		}

	/// <summary>Expand a word into a shell *pattern* for `case` / `[[ == ]]` / `${x#pat}`:
	/// unquoted parts keep their glob metacharacters, quoted parts have them escaped so
	/// they match literally.</summary>
	public string ExpandToPattern(Word word) => ExpandToPattern(word, null);

	/// <summary>As <see cref="ExpandToPattern(Word)"/>; <paramref name="shown"/>, when given, receives the operand as bash's
	/// set -x prints it, in the same pass: every quoted character backslashed (`"x*"` is `\x\*`).</summary>
	public string ExpandToPattern(Word word, System.Text.StringBuilder? shown, bool extglob = false)
		{
		var sb = new System.Text.StringBuilder();
		foreach (var p in word.Parts)
			{
			string text; bool quoted = true;
			switch (p)
				{
				case SingleQuotedPart s: text = s.Value; break;
				case AnsiCQuotedPart a:  text = a.Value; break;
				case DoubleQuotedPart d: text = string.Concat(d.Parts.Select(ExpandPart)); break;
				case TildePart:          text = ExpandPart(p); break;   // a tilde's result matches literally, as bash (red team F12)
				default: text = ExpandPart(p); quoted = false; break;
				}
			sb.Append(quoted ? EscapeGlob(text, extglob) : text);
			if (shown is not null)
				{
				if (quoted) foreach (var c in text) shown.Append('\\').Append(c);
				else shown.Append(text);
				}
			}
		return ShellEncoding.Canonical(sb.ToString());   // as ExpandToString: `$'\xc3\xa9'` matches é
		}

	/// <summary>Expand a word into a regex for `[[ =~ ]]`: quoted parts are literal, except inside a bracket expression,
	/// where bash hands quoted text over as written (`^["[:digit:]"]$` is the class, `["^a"]` a negated set: measured
	/// against bash 5.1, 2026-11-07; both were escaped into literals); there only a `\` is doubled, .NET's escape in a set.</summary>
	public string ExpandToRegex(Word word)
		{
		var sb = new System.Text.StringBuilder();
		foreach (var p in word.Parts)
			{
			string? quoted = p switch
				{
				SingleQuotedPart s => s.Value,
				AnsiCQuotedPart a  => a.Value,
				DoubleQuotedPart d => string.Concat(d.Parts.Select(ExpandPart)),
				_ => null,
				};
			if (quoted is null) { sb.Append(ExpandPart(p)); continue; }
			sb.Append(quoted.Length > 0 && Builtins.EndsInsideSet(sb.ToString())
				? quoted.Replace("\\", "\\\\")
				: System.Text.RegularExpressions.Regex.Escape(quoted));
			}
		return ShellEncoding.Canonical(sb.ToString());
		}

	private static string EscapeGlob(string s, bool extglob = false)
		{
		var sb = new System.Text.StringBuilder();
		// with extglob (`[[ == ]]`), a quoted ( | ) @ + ! is text too: `[[ a == "@(a|b)" ]]` is false, as bash
		foreach (char c in s)
			{
			if (c is '*' or '?' or '[' or '\\' or ']' || (extglob && c is '(' or ')' or '|' or '@' or '+' or '!')) sb.Append('\\');
			sb.Append(c);
			}
		return sb.ToString();
		}

	private static bool HasBraceOrGlob(string s)
		{
		foreach (char c in s) if (c is '{' or '}' or '*' or '?' or '[') return true;
		return false;
		}

	private static bool HasWhitespace(string s)
		{
		foreach (char c in s) if (c is ' ' or '\t' or '\n') return true;
		return false;
		}

	/// <summary>
	/// Recognize the array-spanning forms ${arr[@]}, ${arr[*]}, ${!arr[@]},
	/// ${!arr[*]} for both indexed and associative arrays. Returns the element
	/// (or key) list so the caller can produce one field per element.
	/// </summary>
	/// <summary>The elements a slice selects, `${@:off[:len]}` / `${*:...}` (from $0, as bash) or `${name[@]:off[:len]}` /
	/// `${name[*]:...}` of an array, as a list, so a quoted `@` slice is one field per element; null when raw is no such
	/// slice. After the colon, `-` `=` `?` `+` are the `:` operators (${@:-x}), not an offset (`${@: -1}` is).</summary>
	private List<string>? SliceElements(string raw, out bool star)
		{
		star = false;
		string spec;
		List<string> list;
		bool positional;
		if (raw.Length > 2 && raw[0] is '@' or '*' && raw[1] == ':')
			{
			star = raw[0] == '*';
			spec = raw[2..];
			list = new List<string> { _env.Get("0") };
			list.AddRange(_env.GetPositionals());
			positional = true;
			}
		else
			{
			var m = System.Text.RegularExpressions.Regex.Match(raw, @"^([A-Za-z_][A-Za-z0-9_]*)\[([@*])\]:(.*)$", System.Text.RegularExpressions.RegexOptions.Singleline);
			if (!m.Success) return null;
			var name = m.Groups[1].Value;
			if (_env.IsArray(name)) list = _env.GetArrayValues(name);
			else if (_env.IsAssoc(name)) list = _env.GetAssocValues(name);
			else return null;
			star = m.Groups[2].Value == "*";
			spec = m.Groups[3].Value;
			positional = false;
			}
		if (spec.Length == 0 || spec[0] is '-' or '=' or '?' or '+') return null;
		int colon = FindTopLevelColon(spec);
		var offStr = colon < 0 ? spec : spec[..colon];
		var lenStr = colon < 0 ? null : spec[(colon + 1)..];
		long off = offStr.Trim().Length == 0 ? 0 : EvalArithmetic(offStr);
		long? len = lenStr is null || lenStr.Trim().Length == 0 ? null : EvalArithmetic(lenStr);
		return Slice(list, off, len);
		}

	/// <summary>A slice of a list by bash's rules: a negative offset counts from the end; a negative length is an error
	/// for a list (an array or the positional parameters, unlike a string): "-1: substring expression &lt; 0", and the
	/// top-level command line is abandoned, status 1 (GNU 5.1, measured 2026-11-11; C#Bash counted back from the end
	/// for an array and gave nothing for the positionals).</summary>
	private List<string> Slice(List<string> list, long off, long? len)
		{
		if (len < 0) Abandon($"{len}: substring expression < 0");
		int start = off < 0 ? Math.Max(0, list.Count + (int)off) : (int)Math.Min(off, list.Count);
		int count = len is null ? list.Count - start : (int)Math.Min(len.Value, list.Count - start);
		return list.Skip(start).Take(Math.Max(0, count)).ToList();
		}

	/// <summary>An expansion error that abandons the top-level command line, as bash's do (bad substitution, a negative
	/// list length): the message, then CommandAbortException, status 1; the script goes on with the next line.</summary>
	private void Abandon(string message)
		{
		Console.Error.WriteLine($"{_eval.ErrorPrefix}{message}");
		throw new CommandAbortException();
		}

	private bool TryArrayExpansion(string raw, out List<string> elems, out bool star)
		{
		elems = [];
		star  = false;
		bool keys = raw.StartsWith('!');
		var body  = keys ? raw[1..] : raw;
		// ${arr[@]:1:2} / ${arr[@]/a/b} / ${arr[@]#x} … — element-wise operators: expand
		// through ExpandBraceParam and split the result on spaces (elements with embedded
		// spaces are a known approximation here).
		int at = body.IndexOf("[@]", StringComparison.Ordinal);
		if (at < 0) at = body.IndexOf("[*]", StringComparison.Ordinal);
		if (at > 0 && at + 3 < body.Length && !keys)
			{
			star = body[at + 1] == '*';
			// joined with spaces whatever IFS holds: the elements are split back on them here, and
			// AppendArray then applies `*`'s own joining (_starJoin)
			var saved = _starJoin;
			_starJoin = " ";
			string joined;
			try { joined = ExpandBraceParam(raw); } finally { _starJoin = saved; }
			elems = joined.Length == 0 ? [] : joined.Split(' ').ToList();
			return true;
			}
		if      (body.EndsWith("[@]", StringComparison.Ordinal)) star = false;
		else if (body.EndsWith("[*]", StringComparison.Ordinal)) star = true;
		else return false;
		var name = body[..^3];
		if (name.Length == 0) return false;
		if (keys)
			{
			if (_env.IsArray(name)) { elems = _env.GetArrayKeys(name);  return true; }
			if (_env.IsAssoc(name)) { elems = _env.GetAssocKeys(name);  return true; }
			}
		else
			{
			if (_env.IsArray(name)) { elems = _env.GetArrayValues(name); return true; }
			if (_env.IsAssoc(name)) { elems = _env.GetAssocValues(name); return true; }
			}
		// A plain identifier with no array/assoc defined is an empty array — yields
		// zero fields, matching bash. Non-identifier names (e.g. "#arr" from
		// ${#arr[@]}) are left for ExpandBraceParam to handle.
		return IsIdentifier(name);
		}

	private static bool IsIdentifier(string s)
		{
		if (s.Length == 0 || !(char.IsLetter(s[0]) || s[0] == '_')) return false;
		foreach (char c in s)
			if (!(char.IsLetterOrDigit(c) || c == '_')) return false;
		return true;
		}

	/// <summary>True for a bare name, positional ($1), or special parameter ($# $@ …)
	/// with no operator or subscript — the fast-path for ExpandBraceParam.</summary>
	private static bool IsSimpleParam(string raw)
		{
		if (raw.Length == 1 && "@*#?$!-".IndexOf(raw[0]) >= 0) return true;
		char c0 = raw[0];
		if (!(char.IsLetterOrDigit(c0) || c0 == '_')) return false;
		foreach (char c in raw)
			if (!(char.IsLetterOrDigit(c) || c == '_')) return false;
		return true;
		}

	// ── part expansion ────────────────────────────────────────────────────────

	private string ExpandPart(WordPart part) => part switch
		{
		LiteralPart l              => l.Value,
		SingleQuotedPart s         => s.Value,
		AnsiCQuotedPart a          => a.Value,   // already decoded by lexer
		HeredocBodyPart h          => h.Body,
		DoubleQuotedPart d         => ExpandInDoubleQuotes(d),
		TildePart t                => ExpandTilde(t.Suffix),
		AssignmentArgPart aa       => aa.Index is null
		                              ? $"{aa.Name}={ExpandToString(aa.Value)}"
		                              : aa.Name.EndsWith('+')   // `local a[k]+=v`: the append's `+` goes after the index
		                              ? $"{aa.Name[..^1]}[{ExpandToString(aa.Index)}]+={ExpandToString(aa.Value)}"
		                              : $"{aa.Name}[{ExpandToString(aa.Index)}]={ExpandToString(aa.Value)}",
		VarExpansionPart v         => GetChecked(v.Name, dollarForm: true),
		BraceExpansionPart b       => ExpandBraceParam(b.Raw),
		CommandSubstitutionPart { Command: SubstitutionSyntaxError se } => SubstitutionError(se),
		CommandSubstitutionPart cs => OutsideDoubleQuotes(() => RunSubstitution(cs.Command)),
		ProcessSubstitutionPart ps => OutsideDoubleQuotes(() => RunProcessSubstitution(ps.Command)),
		ArithmeticExpansionPart a  => EvalArithmetic(a.Expression).ToString(),
		_ => ""
		};

	/// <summary>True while a part inside "…" is being expanded: a ${x:-word} there reads its word
	/// as double-quoted text (ExpandOperatorWord).</summary>
	private bool _inDoubleQuotes;

	/// <summary>When set, what `*` forms join with instead of <see cref="ShellEnvironment.StarSeparator"/>
	/// (TryArrayExpansion's element-wise operators, which split their result on spaces).</summary>
	private string? _starJoin;
	private string StarJoin => _starJoin ?? _env.StarSeparator;

	private string ExpandInDoubleQuotes(DoubleQuotedPart d)
		{
		bool outer = _inDoubleQuotes;
		_inDoubleQuotes = true;
		try { return string.Concat(d.Parts.Select(ExpandPart)); }
		finally { _inDoubleQuotes = outer; }
		}

	/// <summary>The command inside $( ) or <( ) has its own quoting: the flag of the word around it
	/// must not reach the words inside it.</summary>
	private string OutsideDoubleQuotes(Func<string> run)
		{
		bool outer = _inDoubleQuotes;
		_inDoubleQuotes = false;
		try { return run(); }
		finally { _inDoubleQuotes = outer; }
		}

	// ── tilde expansion ───────────────────────────────────────────────────────

	private string ExpandTilde(string suffix)
		{
		// ~  or ~/path  →  $HOME/path
		// ~user — not supported yet, return as-is
		var home = TildeHome();
		if (suffix.Length == 0) return home;

		// suffix starts with / or \ already
		return home + suffix;
		}

	/// <summary>A parameter's value, with `set -u`: expanding an unset parameter is an error that
	/// ends a non-interactive shell, as in bash. `$@` and `$*` never are. Until 2026-10-08 `set -u`
	/// was accepted and never enforced.</summary>
	/// <param name="dollarForm">Written `$1` rather than `${1}`: bash then names a positional `$1` in the message.</param>
	private string GetChecked(string name, bool dollarForm = false)
		{
		if (_eval.Options.UnsetError && name.Length > 0 && !_env.IsSet(name) && name is not ("@" or "*"))
			throw Unbound(dollarForm && char.IsAsciiDigit(name[0]) ? "$" + name : name);
		return _env.Get(name);
		}

	/// <summary>bash's message: `x: unbound variable`, `$1: …` for `$1`, `10: …` for `${10}`, `a[1]: …`.</summary>
	private static FatalShellException Unbound(string name) =>
		new($"{name}: unbound variable") { ExpansionError = true };

	private string TildeHome() => ShellEnvironment.TildeHome(_env.Get("HOME"));

	// ── ${VAR...} parameter expansion ────────────────────────────────────────

	private string ExpandBraceParam(string raw)
		{
		if (raw.Length == 0) return "";

		// Fast path: a bare name ($var, $1) or special parameter ($#, $@, $?, …) with
		// no operator/subscript. This is the overwhelmingly common case in hot loops,
		// so skip the operator-detection predicates below and look up directly.
		if (IsSimpleParam(raw)) return GetChecked(raw);

		// ── ${#…} lengths ──────────────────────────────────────────────────────────
		if (raw[0] == '#' && raw.Length > 1)
			{
			var body = raw[1..];
			if (body.EndsWith("[@]", StringComparison.Ordinal) || body.EndsWith("[*]", StringComparison.Ordinal))
				{
				var n = body[..^3];
				if (_env.IsArray(n)) return _env.GetArrayLength(n).ToString();
				if (_env.IsAssoc(n)) return _env.GetAssocLength(n).ToString();
				return _env.IsSet(n) ? "1" : "0";   // a set scalar is one element (bash); it was 0 until 2026-10-12
				}
			int lb0 = body.IndexOf('[');
			if (lb0 > 0 && body.EndsWith(']'))
				return CharCount(ElementValue(body[..lb0], body[(lb0 + 1)..^1])).ToString();   // an unset element is 0 even with set -u (bash)
			if (IsSimpleParam(body)) return CharCount(GetChecked(body)).ToString();
			// ${#x:-y} etc. is not valid bash; fall through to treat as a name
			}

		// ── ${!…} indirection / keys / prefix lists ──────────────────────────────
		if (raw[0] == '!' && raw.Length > 1)
			{
			var body = raw[1..];
			if (body.EndsWith("[@]", StringComparison.Ordinal) || body.EndsWith("[*]", StringComparison.Ordinal))
				{
				var n = body[..^3];
				var keySep = body.EndsWith("[*]", StringComparison.Ordinal) ? StarJoin : " ";   // ${!a[*]} joins as ${a[*]} does
				if (_env.IsArray(n)) return string.Join(keySep, _env.GetArrayKeys(n));
				if (_env.IsAssoc(n)) return string.Join(keySep, _env.GetAssocKeys(n));
				return "";
				}
			if (body.EndsWith('@') || body.EndsWith('*'))
				{
				var prefix = body[..^1];
				if (IsIdentifier(prefix))
					return string.Join(body.EndsWith('*') ? StarJoin : " ", _env.VariableNames().Where(v => v.StartsWith(prefix, StringComparison.Ordinal)).OrderBy(v => v, StringComparer.Ordinal));
				}
			// ${!name} / ${!name<op>…}: resolve the name, then re-expand with the operator
			int opAt = FindOperatorStart(body);
			var target = _env.Get(opAt < 0 ? body : body[..opAt]);
			if (opAt < 0) return ExpandBraceParam(target.Length == 0 ? "" : target);
			return ExpandBraceParam(target + body[opAt..]);
			}

		// ── split into parameter (name + optional subscript) and operator ─────────
		int opStart = FindOperatorStart(raw);
		string param = opStart < 0 ? raw : raw[..opStart];
		string op    = opStart < 0 ? "" : raw[opStart..];

		string name = param; string? sub = null;
		int lb = param.IndexOf('[');
		if (lb > 0 && param.EndsWith(']')) { name = param[..lb]; sub = param[(lb + 1)..^1]; }

		bool isArrayAll = sub is "@" or "*";

		// values the operators act on
		string ValueOf()
			{
			if (sub is null) return _env.Get(name);
			if (isArrayAll)
				{
				// ${a[*]} as one string joins with IFS's first character, ${a[@]} with a space (bash)
				var sep = sub == "*" ? StarJoin : " ";
				if (_env.IsArray(name)) return string.Join(sep, _env.GetArrayValues(name));
				if (_env.IsAssoc(name)) return string.Join(sep, _env.GetAssocValues(name));
				return "";
				}
			return ElementValue(name, sub);
			}
		bool IsSetParam()
			{
			if (sub is null) return _env.IsSet(name);
			if (isArrayAll) return _env.GetArrayLength(name) > 0 || _env.GetAssocLength(name) > 0;
			if (_env.IsAssoc(name)) return _env.HasAssocElement(name, ExpandSubscript(sub));
			return _env.HasArrayElement(name, (int)EvalArithmetic(sub));
			}

		// set -u: an unset parameter is an error for every form but the ${x-…} ${x=…} ${x+…} ${x?…}
		// family (checked below) and whole arrays (${a[@]})
		bool unboundCheck = _eval.Options.UnsetError && !isArrayAll;
		if (op.Length == 0)
			{
			if (unboundCheck && !IsSetParam()) throw Unbound(param);
			return ValueOf();
			}

		// element-wise application for ${arr[@]<op>}
		List<string>? elems = null;
		if (isArrayAll)
			{
			if (_env.IsArray(name)) elems = _env.GetArrayValues(name);
			else if (_env.IsAssoc(name)) elems = _env.GetAssocValues(name);
			else elems = [];
			}

		// ${x:-w} ${x:=w} ${x:+w} ${x:?w} and the colon-less forms
		if (op[0] == ':' && op.Length > 1 && op[1] is '-' or '=' or '+' or '?'
		    || op[0] is '-' or '=' or '+' or '?')
			{
			bool colon = op[0] == ':';
			char kind  = colon ? op[1] : op[0];
			// the word is expanded only when the operator selects it, as in bash: it was expanded
			// first until 2026-10-08, so ${x:-$(cmd)} ran cmd with x set
			string OpWord() => ExpandOperatorWord(op[(colon ? 2 : 1)..]);
			var val    = ValueOf();
			bool unsetOrNull = colon ? val.Length == 0 : !IsSetParam();
			switch (kind)
				{
				case '-': return unsetOrNull ? OpWord() : val;
				case '=':
					if (unsetOrNull) { var w = OpWord(); if (sub is null) _env.Set(name, w); return w; }
					return val;
				case '+': return unsetOrNull ? "" : OpWord();
				case '?':
					if (unsetOrNull)
						{
						var w = OpWord();
						throw new FatalShellException($"{param}: {(w.Length > 0 ? w : "parameter null or not set")}") { ExpansionError = true };
						}
					return val;
				}
			}

		if (unboundCheck && !IsSetParam()) throw Unbound(param);

		// ${x:offset[:length]} substring
		if (op[0] == ':')
			{
			var spec = op[1..];
			int colon = FindTopLevelColon(spec);
			var offStr = colon < 0 ? spec : spec[..colon];
			var lenStr = colon < 0 ? null : spec[(colon + 1)..];
			long off = offStr.Trim().Length == 0 ? 0 : EvalArithmetic(offStr, context: name);   // bash: `s: 1/0: division by 0 …`
			long? len = lenStr is null || lenStr.Trim().Length == 0 ? null : EvalArithmetic(lenStr, context: name);
			if (elems is not null)
				{
				var list = elems;
				if (name == "@" ) list = _env.GetPositionals();
				return string.Join(sub == "*" ? StarJoin : " ", Slice(list, off, len));   // ${a[*]:1} joins as ${a[*]}
				}
			if (name is "@" or "*")
				{
				var list = new List<string> { _env.Get("0") }; list.AddRange(_env.GetPositionals());
				return string.Join(name == "*" ? StarJoin : " ", Slice(list, off, len));   // ${*:2} joins as $*
				}
			var s = ValueOf();
			int n = CharCount(s);   // offsets count characters, not UTF-16 units (an emoji is one)
			int st = off < 0 ? Math.Max(0, n + (int)off) : (int)Math.Min(off, n);
			int stop = len is null ? n : len < 0 ? n + (int)len : (int)Math.Min(st + len.Value, n);
			if (stop <= st) return "";
			int a = Utf16Offset(s, st), b = Utf16Offset(s, stop);
			return s[a..b];
			}

		// ${x^^pat} ${x,,pat} ${x^pat} ${x,pat} case modification
		if (op[0] is '^' or ',')
			{
			bool all = op.Length > 1 && op[1] == op[0];
			bool upper = op[0] == '^';
			var pat = op[(all ? 2 : 1)..];
			string Apply(string s)
				{
				if (s.Length == 0) return s;
				var chars = s.ToCharArray();
				int n = all ? chars.Length : 1;
				for (int i = 0; i < n; i++)
					{
					if (pat.Length > 0 && !Glob.Match(pat, chars[i].ToString())) continue;
					chars[i] = upper ? char.ToUpperInvariant(chars[i]) : char.ToLowerInvariant(chars[i]);
					}
				return new string(chars);
				}
			return elems is not null ? string.Join(" ", elems.Select(Apply)) : Apply(ValueOf());
			}

		// ${x@Q} ${x@U} ${x@u} ${x@L} ${x@E} ${x@P} ${x@a} ${x@A}
		if (op[0] == '@' && op.Length == 2)
			{
			string Xf(string s) => op[1] switch
				{
				'Q' => PrintfFormatter.ShellQuote(s).Length == 0 ? "''" : QuoteForQ(s),
				'U' => s.ToUpperInvariant(),
				'u' => s.Length > 0 ? char.ToUpperInvariant(s[0]) + s[1..] : s,
				'L' => s.ToLowerInvariant(),
				'E' => Bash.Lexer.Lexer.DecodeAnsiC(s),   // as $'...' (it returned the value as it was: bugs list 25)
				'P' => _eval.ExpandPrompt(s),   // as a prompt string; it returned the value as it was (bugs list 24)
				'a' => Attrs(name),
				'A' => $"{name}={QuoteForQ(s)}",
				_   => s,
				};
			return elems is not null ? string.Join(" ", elems.Select(Xf)) : Xf(ValueOf());
			}

		// ${x#pat} ${x##pat} ${x%pat} ${x%%pat}
		if (op[0] is '#' or '%')
			{
			bool greedy = op.Length > 1 && op[1] == op[0];
			var pat = ExpandOperand(op[(greedy ? 2 : 1)..], pattern: true);
			string Apply(string s) => op[0] == '#'
				? StripPrefix(s, pat, greedy)
				: StripSuffix(s, pat, greedy);
			return elems is not null ? string.Join(" ", elems.Select(Apply)) : Apply(ValueOf());
			}

		// ${x/pat/rep} ${x//pat/rep} ${x/#pat/rep} ${x/%pat/rep}
		if (op[0] == '/')
			{
			bool all = op.Length > 1 && op[1] == '/';
			var rest = op[(all ? 2 : 1)..];
			char anchor = '\0';
			// an anchor only after ONE /: after // a # or % is the pattern's own (daq-a1, 2026-11-12: ${p//%X%/R} was read as
			// the end anchor and replaced nothing; GNU replaces every %X%)
			if (!all && rest.Length > 0 && rest[0] is '#' or '%') { anchor = rest[0]; rest = rest[1..]; }
			int sep = FindPatternSlash(rest);
			var pat = ExpandOperand(sep < 0 ? rest : rest[..sep], pattern: true);
			var rep = sep < 0 ? "" : ExpandOperand(rest[(sep + 1)..], pattern: false);
			string Apply(string s) => PatternReplace(s, pat, rep, all, anchor);
			return elems is not null ? string.Join(" ", elems.Select(Apply)) : Apply(ValueOf());
			}

		// abandons the line, status 1, as bash (it printed the message and went on with the line, status 0, until 2026-11-11)
		Abandon($"${{{raw}}}: bad substitution");
		return "";
		}

	private string QuoteForQ(string s) => s.Length == 0 ? "''" : "'" + s.Replace("'", "'\\''") + "'";
	/// <summary>The word of `${x:-word}` / `${x:=word}` / `${x:+word}` / `${x:?word}` as ONE string
	/// (an assignment value, `:=`, `?`'s message, any string context): tilde, parameter, command
	/// and arithmetic expansion and quote removal, the word's own blanks kept, nothing split or
	/// globbed. Inside "…" it reads as double-quoted text. Until 2026-10-08 the parts were split
	/// and re-joined with single spaces, so `x=${u:-$w}` collapsed the blanks inside `$w`. In a
	/// list of fields ExpandToFields expands the word in place instead (ProcessOperatorWord).</summary>
	private string ExpandOperatorWord(string word)
		{
		if (word.Length == 0) return word;
		if (word.IndexOfAny(['$', '"', '\'', '`', '~', '\\']) < 0) return word;
		try
			{
			if (_inDoubleQuotes)
				return string.Concat(Parser.Parser.ParseDoubleQuotedText(RemoveTopLevelDoubleQuotes(word)).Select(ExpandPart));
			var sb = new System.Text.StringBuilder();
			foreach (var (segment, blank) in SplitAtBlanks(word))
				sb.Append(blank ? segment : string.Concat(Parser.Parser.ParseWords(segment).Select(ExpandToString)));
			return sb.ToString();
			}
		catch (Exception ex) when (ex is Lexer.LexException or Parser.ParseException)
			{
			return word;
			}
		}

	/// <summary>`${x-w}` `${x:-w}` `${x+w}` `${x:+w}` on a scalar or one element: true, with the
	/// operator's WORD (unexpanded, for the caller to expand in its own context) when the operator
	/// selects it, else the parameter's value. False for every other form: lengths, indirection,
	/// `$@`/`$*`, whole arrays, and the other operators, which keep the string path.</summary>
	private bool TryOperatorWord(string raw, out string? word, out string? value)
		{
		word = value = null;
		if (raw.Length < 3 || raw[0] is '#' or '!' or '@' or '*') return false;
		int opStart = FindOperatorStart(raw);
		if (opStart < 0) return false;
		string param = raw[..opStart], op = raw[opStart..];
		int k = op[0] == ':' ? 1 : 0;
		if (op.Length <= k || op[k] is not ('-' or '+')) return false;
		if (param.EndsWith("[@]", StringComparison.Ordinal) || param.EndsWith("[*]", StringComparison.Ordinal)) return false;
		// the value without set -u's check: these operators are how a script tests for unset
		int lb = param.IndexOf('[');
		string val = lb > 0 && param.EndsWith(']') ? ElementValue(param[..lb], param[(lb + 1)..^1]) : _env.Get(param);
		bool unsetOrNull = k == 1 ? val.Length == 0 : !ParamIsSet(param);
		bool takesWord = op[k] == '-' ? unsetOrNull : !unsetOrNull;
		if (takesWord) word = op[(k + 1)..];
		else value = op[k] == '-' ? val : "";
		return true;
		}

	private bool ParamIsSet(string param)
		{
		int lb = param.IndexOf('[');
		if (lb > 0 && param.EndsWith(']'))
			{
			string name = param[..lb], sub = param[(lb + 1)..^1];
			if (_env.IsAssoc(name)) return _env.HasAssocElement(name, ExpandSubscript(sub));
			return _env.HasArrayElement(name, (int)EvalArithmetic(sub));
			}
		return _env.IsSet(param);
		}

	/// <summary>An operator word cut at its top-level blanks (outside quotes, `$( )`, `${ }`,
	/// backquotes and backslash escapes): the words, and the blank runs between them.</summary>
	private static List<(string Text, bool Blank)> SplitAtBlanks(string s)
		{
		var segments = new List<(string, bool)>();
		var sb = new System.Text.StringBuilder();
		bool inBlank = false;
		for (int i = 0; i < s.Length; )
			{
			char c = s[i];
			bool isBlank = c is ' ' or '\t' or '\n';
			if (isBlank != inBlank && sb.Length > 0) { segments.Add((sb.ToString(), inBlank)); sb.Clear(); }
			inBlank = isBlank;
			// quotes, backquotes, $( ) and ${ } are whole units (Lexer.ConstructEnd); a blank inside one
			// separates nothing; an escaped character is part of the word
			int next = c == '\\' && i + 1 < s.Length ? i + 2
			         : c is '\'' or '"' or '`' || (c == '$' && i + 1 < s.Length && s[i + 1] is '(' or '{' or '\'') ? SkipConstruct(s, i)
			         : i + 1;
			sb.Append(s, i, next - i);
			i = next;
			}
		if (sb.Length > 0) segments.Add((sb.ToString(), inBlank));
		return segments;
		}

	/// <summary>An operator word inside "…" with its own top-level `"` removed: there they only
	/// toggle quoting, and the whole word is quoted either way ("${x:-"a b"}" is `a b`). Escaped
	/// quotes and anything inside `$( )`, `${ }` or backquotes are kept.</summary>
	private static string RemoveTopLevelDoubleQuotes(string s)
		{
		if (s.IndexOf('"') < 0 && !s.Contains("\\}")) return s;
		var sb = new System.Text.StringBuilder(s.Length);
		for (int i = 0; i < s.Length; )
			{
			char c = s[i];
			if (c == '"') { i++; continue; }   // a top-level quote only toggles quoting here
			if (c == '\\' && i + 1 < s.Length && s[i + 1] == '}') { sb.Append('}'); i += 2; continue; }   // \} is a brace (bash)
			// an escaped character, a backquote or a $( ) / ${ } is copied whole (Lexer.ConstructEnd)
			int next = c == '\\' && i + 1 < s.Length ? i + 2
			         : c == '`' || (c == '$' && i + 1 < s.Length && s[i + 1] is '(' or '{') ? SkipConstruct(s, i)
			         : i + 1;
			sb.Append(s, i, next - i);
			i = next;
			}
		return sb.ToString();
		}

	private string Attrs(string name)
		{
		var sb = new System.Text.StringBuilder();
		if (_env.IsArray(name)) sb.Append('a');
		if (_env.IsAssoc(name)) sb.Append('A');
		if (_env.IsInteger(name)) sb.Append('i');
		if (_env.IsReadonly(name)) sb.Append('r');
		if (_env.IsExported(name)) sb.Append('x');
		return sb.ToString();
		}

	/// <summary>Value of name[sub]: arithmetic index for indexed arrays (negative counts
	/// from the end), expanded literal key for associative arrays.</summary>
	private string ElementValue(string name, string sub)
		{
		if (_env.IsAssoc(name)) return _env.GetAssocElement(name, ExpandSubscript(sub));
		// an indexed subscript in double quotes (${A["1"]}): the quotes go before the arithmetic, as bash; it was an
		// error. Single quotes stay an error, as in bash ("bad array subscript").
		if (sub.Contains('"')) sub = ExpandSubscript(sub);
		if (_env.IsArray(name)) return _env.GetArrayElement(name, (int)EvalArithmetic(sub));
		// a scalar used with a subscript: index 0 is the scalar itself
		return EvalArithmetic(sub) == 0 ? _env.Get(name) : "";
		}

	/// <summary>Index of the first operator character after the parameter name (and its
	/// optional [subscript]); -1 when the whole string is a parameter.</summary>
	private static int FindOperatorStart(string raw)
		{
		int i = 0;
		if (raw.Length > 0 && (char.IsLetter(raw[0]) || raw[0] == '_'))
			while (i < raw.Length && (char.IsLetterOrDigit(raw[i]) || raw[i] == '_')) i++;
		else if (raw.Length > 0 && char.IsAsciiDigit(raw[0]))
			while (i < raw.Length && char.IsAsciiDigit(raw[i])) i++;
		else if (raw.Length > 0 && "@*#?$!-0".IndexOf(raw[0]) >= 0)
			i = 1;
		else
			return -1;
		if (i < raw.Length && raw[i] == '[')
			{
			int depth = 1; i++;
			while (i < raw.Length && depth > 0) { if (raw[i] == '[') depth++; else if (raw[i] == ']') depth--; i++; }
			}
		return i >= raw.Length ? -1 : i;
		}

	private static int FindTopLevelColon(string s)
		{
		int depth = 0;
		for (int i = 0; i < s.Length; i++)
			{
			if (s[i] == '(') depth++;
			else if (s[i] == ')') depth--;
			else if (s[i] == ':' && depth == 0) return i;
			}
		return -1;
		}

	/// <summary>The '/' ending the pattern of `${x/pat/rep}`: not escaped, not inside quotes or an
	/// expansion (`${p//"/x"/y}`, `${p//$(echo /)/y}`).</summary>
	private static int FindPatternSlash(string s)
		{
		for (int i = 0; i < s.Length; )
			{
			char c = s[i];
			if (c == '\\') { i += 2; continue; }
			if (c is '\'' or '"' or '`' || (c == '$' && i + 1 < s.Length && (s[i + 1] is '{' or '(' or '\''))) { i = SkipConstruct(s, i); continue; }
			if (c == '/') return i;
			i++;
			}
		return -1;
		}

	// ── the operands of ${x#pat} ${x%pat} ${x/pat/rep} ───────────────────────
	// Until 2026-10-03 they were used RAW: `${p#"$prefix"}`, `${p//$o/$n}` and even `${p%%"/z"}`
	// silently returned the input, because neither the expansions nor the quotes in them were
	// processed. In bash the pattern undergoes tilde, parameter, command and arithmetic expansion;
	// a QUOTED part matches literally while an unquoted expansion's result stays a pattern. The
	// replacement undergoes the same expansions and quote removal. Scanned here from the raw text,
	// not through the word parser, because the lexer drops an unquoted backslash's quoting (`\*`
	// would become a live `*`).

	/// <summary>Expand a pattern (<paramref name="pattern"/>: glob text with literal parts escaped)
	/// or a replacement (plain text) from its raw source.</summary>
	private string ExpandOperand(string raw, bool pattern)
		{
		if (raw.IndexOfAny(['$', '"', '\'', '`', '~', '\\']) < 0) return raw;
		var sb = new System.Text.StringBuilder(raw.Length);
		int i = 0;
		while (i < raw.Length)
			{
			char c = raw[i];
			if (c == '\\' && i + 1 < raw.Length)
				{
				if (pattern) sb.Append(c).Append(raw[i + 1]);   // the glob engine honors the escape
				else sb.Append(raw[i + 1]);                       // quote removal
				i += 2;
				continue;
				}
			bool quoted = c is '\'' or '"' || (c == '$' && i + 1 < raw.Length && raw[i + 1] == '\'');
			bool expansion = c == '`' || (c == '$' && i + 1 < raw.Length && IsExpansionStart(raw[i + 1]));
			if (quoted || expansion)
				{
				int end = SkipConstruct(raw, i);
				var text = ExpandSegment(raw[i..end]);
				sb.Append(pattern && quoted ? Glob.Escape(text) : text);   // unquoted expansion: stays a pattern
				i = end;
				continue;
				}
			if (c == '~' && i == 0)
				{
				int end = raw.IndexOf('/');
				if (end < 0) end = raw.Length;
				var home = ExpandSegment(raw[..end]);
				sb.Append(pattern ? Glob.Escape(home) : home);
				i = end;
				continue;
				}
			sb.Append(c);
			i++;
			}
		return sb.ToString();
		}

	private static bool IsExpansionStart(char n) =>
		char.IsLetter(n) || n == '_' || char.IsAsciiDigit(n) || n is '{' or '(' or '@' or '*' or '#' or '?' or '$' or '!' or '-';

	/// <summary>Expand one quoted or `$` construct (or `~prefix`) to its text. The parse is cached
	/// by source text (words are immutable): re-lexing it on every use made a pattern operation in
	/// a loop ~4 µs (measured 2026-10-03), barely ahead of Git Bash.</summary>
	private string ExpandSegment(string seg)
		{
		if (!s_segmentWords.TryGetValue(seg, out var words))
			{
			try { words = Parser.Parser.ParseWords(seg); }
			catch (Exception ex) when (ex is Lexer.LexException or Parser.ParseException) { return seg; }
			if (s_segmentWords.Count > 1024) s_segmentWords.Clear();
			s_segmentWords[seg] = words;
			}
		return words.Count == 1 ? ExpandToString(words[0]) : string.Join(" ", words.Select(ExpandToString));
		}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, List<Word>> s_segmentWords = new(StringComparer.Ordinal);

	/// <summary>Index just past the quoted or `$`/backtick construct starting at <paramref name="i"/>
	/// (Lexer.ConstructEnd, the one matcher); an unclosed one runs to the end of the text.</summary>
	private static int SkipConstruct(string s, int i)
		{
		int end = Lexer.Lexer.ConstructEnd(s, i);
		return end < 0 ? s.Length : Math.Min(end, s.Length);
		}

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, bool), System.Text.RegularExpressions.Regex> s_replaceRegex = new();

	/// <summary>Pattern substitution: longest match of a glob pattern, first or all
	/// occurrences, optionally anchored at the start ('#') or end ('%').</summary>
	private string PatternReplace(string s, string pat, string rep, bool all, char anchor)
		{
		if (pat.Length == 0) return s;
		bool nocase = _eval.Options.NoCaseMatch;
		if (Glob.TryLiteral(pat, out var lit) && lit.Length > 0)
			{
			// no live pattern character: plain string operations (no regex built per call)
			var cmp = nocase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
			if (anchor == '#') return s.StartsWith(lit, cmp) ? rep + s[lit.Length..] : s;
			if (anchor == '%') return s.EndsWith(lit, cmp) ? s[..^lit.Length] + rep : s;
			if (all) return s.Replace(lit, rep, cmp);
			int at = s.IndexOf(lit, cmp);
			return at < 0 ? s : s[..at] + rep + s[(at + lit.Length)..];
			}
		var body = Glob.ToRegexBody(pat);
		string rx = anchor switch { '#' => "^" + body, '%' => body + "\\z", _ => body };   // \z: not before a final newline
		var key = (rx, nocase);
		if (!s_replaceRegex.TryGetValue(key, out var re))
			{
			re = new System.Text.RegularExpressions.Regex(rx,
				(nocase ? System.Text.RegularExpressions.RegexOptions.IgnoreCase : 0) | System.Text.RegularExpressions.RegexOptions.Singleline);
			if (s_replaceRegex.Count > 512) s_replaceRegex.Clear();
			s_replaceRegex[key] = re;
			}
		var repl = rep.Replace("$", "$$");
		if (anchor != '\0' || !all)
			{
			var m = re.Match(s);
			return m.Success ? s[..m.Index] + rep + s[(m.Index + m.Length)..] : s;
			}
		return re.Replace(s, repl);
		}

	// ── brace expansion  {a,b,c}  {1..5}  {a..z} ────────────────────────────

	/// <summary>
	/// Expand shell brace expressions in a fully-expanded string field.
	/// e.g. "pre{a,b}suf" → ["preasuf","prebsuf"]
	///      "{1..3}"      → ["1","2","3"]
	/// </summary>
	private static List<string> ExpandBraces(string s)
		{
		// Find the first unescaped {
		int open = FindBraceOpen(s);
		if (open < 0) return [s];

		// Find matching }
		int close = FindBraceClose(s, open);
		if (close < 0) return [s];

		string pre  = s[..open];
		string body = s[(open + 1)..close];
		string post = s[(close + 1)..];

		// Range expansion {x..y} or {x..y..incr}
		var rangeParts = body.Split("..");
		if (rangeParts.Length >= 2)
			{
			var rangeItems = ExpandRange(rangeParts);
			if (rangeItems is not null)
				return rangeItems.SelectMany(r => ExpandBraces(pre + r + post)).ToList();
			}

		// Comma list — must split respecting nested braces
		var items = SplitBraceItems(body);
		if (items.Count < 2) return [s]; // no comma → not a brace expansion

		return items.SelectMany(item => ExpandBraces(pre + item + post)).ToList();
		}

	private static int FindBraceOpen(string s)
		{
		for (int i = 0; i < s.Length; i++)
			if (s[i] == '{') return i;
		return -1;
		}

	private static int FindBraceClose(string s, int openIdx)
		{
		int depth = 1;
		for (int i = openIdx + 1; i < s.Length; i++)
			{
			if (s[i] == '{') depth++;
			else if (s[i] == '}') { depth--; if (depth == 0) return i; }
			}
		return -1;
		}

	private static List<string> SplitBraceItems(string body)
		{
		var items = new List<string>();
		int depth = 0, start = 0;
		for (int i = 0; i < body.Length; i++)
			{
			if      (body[i] == '{') depth++;
			else if (body[i] == '}') depth--;
			else if (body[i] == ',' && depth == 0)
				{ items.Add(body[start..i]); start = i + 1; }
			}
		items.Add(body[start..]);
		return items;
		}

	private static List<string>? ExpandRange(string[] parts)
		{
		string from = parts[0], to = parts[1];
		int step = parts.Length >= 3 && int.TryParse(parts[2], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var s) ? Math.Abs(s) : 1;
		if (step == 0) step = 1;

		// Numeric range
		if (long.TryParse(from, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var iFrom) && long.TryParse(to, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var iTo))
			{
			var result = new List<string>();
			int width = Math.Max(from.Length, to.Length);
			bool pad = (from.StartsWith('0') && from.Length > 1) ||
			           (to.StartsWith('0')   && to.Length   > 1);
			long dir = iTo >= iFrom ? 1 : -1;
			for (long v = iFrom; dir > 0 ? v <= iTo : v >= iTo; v += dir * step)
				result.Add(pad ? v.ToString().PadLeft(width, '0') : v.ToString());
			return result;
			}

		// Character range
		if (from.Length == 1 && to.Length == 1)
			{
			var result = new List<string>();
			int dir = to[0] >= from[0] ? 1 : -1;
			for (int v = from[0]; dir > 0 ? v <= to[0] : v >= to[0]; v += dir * step)
				result.Add(((char)v).ToString());
			return result;
			}

		return null;
		}

	// ── glob expansion ────────────────────────────────────────────────────────

	/// <summary>
	/// If a field contains unquoted glob characters (* ? [) and matches at least one
	/// filesystem entry, returns the sorted matches (with the pattern's own directory
	/// prefix and separator, never a synthetic `.\`). No match: the field itself, or
	/// nothing under `nullglob`, or an error under `failglob`.
	/// </summary>
	private List<string> GlobExpand(string field)
		{
		if (!ContainsGlob(field)) return [field];
		var o = _eval.Options;
		List<string> matches;
		try { matches = Glob.Expand(field, o.DotGlob, o.NoCaseGlob, o.GlobStar); }
		catch { matches = []; }
		if (matches.Count > 0) return matches;
		if (o.FailGlob) throw new EvalException($"no match: {Glob.Unmark(field)}");
		if (o.NullGlob) return [];
		return [field];
		}

	private static bool ContainsGlob(string s)
		{
		foreach (char c in s)
			if (c is '*' or '?' or '[') return true;
		return false;
		}

	// ── command substitution ──────────────────────────────────────────────────

	/// <summary>Run a `$( )` body as a subshell: output captured (trailing newlines
	/// trimmed), variable/cwd changes discarded, `exit` ends only the substitution. The
	/// exit status is recorded in <see cref="LastSubstStatus"/> and `$?`.</summary>
	/// <summary>A substitution whose body did not parse (item 6, phase 3), met now as bash meets it:
	/// bash's message, then for `$( )` (parsed by the shell running the command) the top-level command
	/// is abandoned; a backquote body is parsed in the substitution's own process, so only it fails,
	/// status 2, giving nothing (measured, bash 5.1).</summary>
	private string SubstitutionError(SubstitutionSyntaxError se)
		{
		_eval.ReportSubstitutionError(se);
		if (!se.Backquoted) throw new CommandAbortException();
		LastSubstStatus = 2;
		_env.LastExitCode = 2;
		return "";
		}

	private string RunSubstitution(Node command)
		{
		var captured = new System.Text.StringBuilder();
		var oldOut = ConsoleMux.OutSlot;
		var oldRaw = ConsoleMux.Raw;
		bool oldCap = ConsoleMux.Capturing;
		using var sw = new System.IO.StringWriter(captured, System.Globalization.CultureInfo.InvariantCulture) { NewLine = "\n" };   // invariant: the current culture loads ICU in every $( )
		var snap = _env.TakeSnapshot();
		var mark = _eval.EnterSubshell();   // functions, options, traps, aliases it sets vanish with it
		// -e is off inside unless `shopt -s inherit_errexit`, as bash's: `x=$(false; echo hi)` is hi. It was kept, and ended
		// the substitution (bugs list 44)
		if (!_eval.Options.Shopt("inherit_errexit")) _eval.Options.ExitOnError = false;
		bool debugOff = _eval.SuspendDebug();   // DEBUG and RETURN stay outside unless -T
		int callerLine = _env.CurrentLine;
		int lineBase = _eval.EnterLineBase();   // its lines count from the line of the command it is in
		int status = 0;   // read by the finally if Execute throws past the catches
		ConsoleMux.SetOut(sw);
		ConsoleMux.Raw = null;
		ConsoleMux.Capturing = true;   // byte-builtins must write text into the capture
		_eval.XtraceDepth++;           // set -x: `++` for what runs in here
		try   { status = _eval.Execute(command); }
		catch (ExitException ex) { status = ex.Code; }
		catch (BrokenPipeException) { status = 141; }
		catch (CommandAbortException) { status = 1; }   // a bad `$( )` inside ends this one only (bash: its own process)
		finally
			{
			_eval.XtraceDepth--;
			status = SubshellExitTrap(mark, status);   // still captured: its output is part of the result
			_eval.DropSubshellRedirects(mark);         // its own `exec > f` ends with it
			ConsoleMux.SetOut(oldOut); ConsoleMux.Raw = oldRaw; ConsoleMux.Capturing = oldCap;
			_env.RestoreSnapshot(snap);
			_eval.LeaveSubshell(mark);
			_eval.ResumeDebug(debugOff);
			_eval.LeaveLineBase(lineBase);
			_env.CurrentLine = callerLine;   // the caller's $LINENO, which the body's commands moved
			}
		LastSubstStatus = status;
		_env.LastExitCode = status;
		return TrimLineEnds(captured.ToString());
		}

	/// <summary>`$( )`'s trailing newlines removed, a Windows program's CRLF counting as one: `v=$(nupkg.exe --version)`
	/// was "1.0\r" and `[ "$v" = 1.0 ]` false (DECISIONS 2026-11-05 "RULED: Windows programs' CRLF lines"). A CR that
	/// is not before an LF stays, as does every CRLF inside the value.</summary>
	internal static string TrimLineEnds(string s)
		{
		int end = s.Length;
		while (end > 0 && s[end - 1] == '\n')
			{
			end--;
			if (end > 0 && s[end - 1] == '\r') end--;
			}
		return end == s.Length ? s : s[..end];
		}

	/// <summary>A substitution's own EXIT trap, run before its output is released; an `exit` in the
	/// trap sets the substitution's status rather than ending the parent.</summary>
	private int SubshellExitTrap(Evaluator.SubshellMark mark, int status)
		{
		_env.LastExitCode = status;   // the trap's $? is the status it leaves with, as bash's (bugs list 45)
		try { _eval.SubshellExitTrap(mark); }
		catch (ExitException ex) { return ex.Code; }
		catch (BrokenPipeException) { return 141; }
		return status;
		}

	/// <summary>Characters as bash counts them in a UTF-8 locale: a surrogate pair (one code point
	/// beyond the BMP, e.g. an emoji) is ONE, and so is a lone surrogate (an undecodable byte kept
	/// by ShellEncoding). `${#s}` counted UTF-16 units, so "😀" was 2 (found 2026-10-05).</summary>
	internal static int CharCount(string s)
		{
		int n = s.Length;
		for (int i = 0; i + 1 < s.Length; i++)
			if (char.IsHighSurrogate(s[i]) && char.IsLowSurrogate(s[i + 1])) { n--; i++; }
		return n;
		}

	/// <summary>The UTF-16 offset of character <paramref name="index"/> (see <see cref="CharCount"/>).</summary>
	internal static int Utf16Offset(string s, int index)
		{
		int i = 0;
		for (int c = 0; c < index && i < s.Length; c++)
			i += char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1]) ? 2 : 1;
		return i;
		}

	// ── process substitution (DECISIONS 2026-09-04 #6: temp-file emulation) ──────

	/// <summary>Temp files created by `&lt;( )` on this thread, released by the evaluator
	/// once the node whose expansion created them has finished (see Evaluator.Execute).</summary>
	[ThreadStatic] private static List<string>? _procSubFiles;

	public static int ProcSubMark() => _procSubFiles?.Count ?? 0;

	public static void ReleaseProcSubs(int mark)
		{
		var list = _procSubFiles;
		if (list is null || list.Count <= mark) return;
		for (int i = list.Count - 1; i >= mark; i--)
			{
			try { File.Delete(list[i]); } catch { }
			list.RemoveAt(i);
			}
		}

	/// <summary>`&lt;(cmd)`: run cmd to completion with stdout in a temp file; expand to its
	/// path, in the shell's form (`F:/TEMP/bash-procsub-&lt;id&gt;`). The file lives until the enclosing command has finished.</summary>
	private string RunProcessSubstitution(Node command)
		{
		var path = Path.Combine(ShellEnvironment.TempFolder, "bash-procsub-" + Guid.NewGuid().ToString("N")[..12]);
		var oldOut = ConsoleMux.OutSlot;
		var oldRaw = ConsoleMux.Raw;
		bool oldCap = ConsoleMux.Capturing;
		var snap = _env.TakeSnapshot();
		var mark = _eval.EnterSubshell();
		bool debugOff = _eval.SuspendDebug();   // as for $( )
		int callerLine = _env.CurrentLine;
		int lineBase = _eval.EnterLineBase();   // as for $( )
		int status = 0;
		using (var fs = ShellFile.Create(path))   // shared: an external inside writes to it through its own handle
		using (var sw = new StreamWriter(fs, ShellEncoding.Utf8) { NewLine = "\n", AutoFlush = true })
			{
			ConsoleMux.SetOut(sw);
			ConsoleMux.Raw = fs;
			ConsoleMux.Capturing = false;
			_eval.XtraceDepth++;
			try   { status = _eval.Execute(command); }
			catch (ExitException ex) { status = ex.Code; }
			catch (BrokenPipeException) { status = 141; }
			catch (CommandAbortException) { status = 1; }   // as for $( )
			finally
				{
				_eval.XtraceDepth--;
				status = SubshellExitTrap(mark, status);
				_eval.DropSubshellRedirects(mark);
				try { sw.Flush(); } catch { }
				ConsoleMux.SetOut(oldOut); ConsoleMux.Raw = oldRaw; ConsoleMux.Capturing = oldCap;
				_env.RestoreSnapshot(snap);
				_eval.LeaveSubshell(mark);
				_eval.ResumeDebug(debugOff);
				_eval.LeaveLineBase(lineBase);
				_env.CurrentLine = callerLine;
				}
			}
		(_procSubFiles ??= []).Add(path);
		_ = status;   // like bash, the substitution's status does not become $?
		// the shell's form, forward slashes: it expanded to `F:\TEMP\bash-procsub-<id>` until 2026-10-31 (a backslash is
		// the shell's escape; every path the shell hands back is forward slash, DECISIONS 2026-09-11)
		return csPath.FromNative(path).Shell;
		}

	// ── arithmetic expansion ──────────────────────────────────────────────────

	private sealed class ArithVars(WordExpander owner) : IArithVars
		{
		private readonly WordExpander _o = owner;
		private int _depth;
		// bash's MAX_EXPR_RECURSION_LEVEL is 1024; here each level is a dozen parser frames, and 1024 overflowed the stack
		// at ~630 (measured 2026-10-19): a value chain deeper than 64 is an error here
		private const int MaxDepth = 64;

		public long Get(string name, string? subscript)
			{
			var env = _o._env;
			string val;
			if (subscript is not null)
				{
				if (_o._eval.Options.UnsetError && !_o.ParamIsSet($"{name}[{subscript}]")) throw Unbound($"{name}[{subscript}]");
				if (env.IsAssoc(name)) val = env.GetAssocElement(name, _o.ExpandSubscript(subscript));
				else val = env.GetArrayElement(name, (int)_o.EvalArithmetic(subscript));
				}
			else val = _o.GetChecked(name);   // set -u: an unset name in arithmetic is an error too
			if (val.Length == 0) return 0;
			if (long.TryParse(val, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n)) return n;
			// bash evaluates a non-numeric value as an expression itself (x="y+1"), and its errors are that expression's:
			// `x='1+'; $((x))` was 0 (bash: "1+: syntax error: operand expected", the command abandoned), and a value
			// naming itself was cut off as 0 at depth 8 (bash: "expression recursion level exceeded") (red team, 2026-10-19)
			if (_depth >= MaxDepth) throw new ArithException($"{val}: expression recursion level exceeded (error token is \"{val}\")");
			_depth++;
			try { return _o.EvalArithmetic(val); }
			finally { _depth--; }
			}

		public void Set(string name, string? subscript, long value)
			{
			var env = _o._env;
			if (subscript is not null)
				{
				if (env.IsAssoc(name)) env.SetAssocElement(name, _o.ExpandSubscript(subscript), value.ToString());
				else env.SetArrayElement(name, (int)_o.EvalArithmetic(subscript), value.ToString());
				}
			else env.Set(name, value.ToString());
			}
		}

	private ArithVars? _arithVars;

	// how deep evaluations nest (a subscript, a variable holding an expression): only the outermost decides an error's fate
	private int _arithDepth;

	/// <summary>Evaluate an arithmetic text. An error abandons the line, as bash's expansion errors (`$(( 1/0 ))`, a
	/// substring offset, a subscript, an integer variable's value: measured against bash 5.1, 2026-11-15); with
	/// <paramref name="command"/> (`let`, `(( ))`, `for (( ))`, `[[ -eq ]]`) it is thrown, for the command to report
	/// and return 1. A nested evaluation passes it up to the outermost.</summary>
	public long EvalArithmetic(string expr, bool command = false, string? context = null)
		{
		_arithDepth++;
		try
			{
			expr = ExpandVarsInArith(expr);   // untrimmed: a message shows the end of the text as written (the parser trims)
			_arithVars ??= new ArithVars(this);
			return ArithParser.Evaluate(expr, _arithVars);
			}
		catch (ArithException ex) when (!command && _arithDepth == 1) { Abandon(context is null ? ex.Message : $"{context}: {ex.Message}"); throw; }
		finally { _arithDepth--; }
		}

	public string ExpandArith(string expr) => ExpandVarsInArith(expr.Trim());

	/// <summary>An arithmetic text with its `$` expansions done and its spacing kept, for set -x; evaluate the result with
	/// <see cref="EvalExpandedArithmetic"/>, so a `$( )` in it runs once.</summary>
	public string ExpandArithText(string expr) => ExpandVarsInArith(expr);

	/// <summary>Evaluate an arithmetic text whose `$` expansions are done (<see cref="ExpandArithText"/>).</summary>
	public long EvalExpandedArithmetic(string expanded, bool command = false)
		{
		_arithDepth++;
		try
			{
			_arithVars ??= new ArithVars(this);
			return ArithParser.Evaluate(expanded, _arithVars);
			}
		catch (ArithException ex) when (!command && _arithDepth == 1) { Abandon(ex.Message); throw; }
		finally { _arithDepth--; }
		}

	/// <summary>Perform the `$var` / `${…}` / `$(…)` expansions inside an arithmetic
	/// expression before it is parsed. Bare identifiers are left for the parser, which
	/// resolves (and can assign) them through <see cref="IArithVars"/>.</summary>
	private string ExpandVarsInArith(string expr)
		{
		if (!expr.Contains('$') && !expr.Contains('`')) return expr;
		var sb = new System.Text.StringBuilder();
		int i = 0;
		while (i < expr.Length)
			{
			if (expr[i] == '`')
				{
				// `cmd` inside arithmetic: run it and splice the output, as $( ) is (bash expands both before the
				// arithmetic). `${d:0:`expr index "$d" "#"`-1}` was "Unexpected '`' in arithmetic expression"
				// (2026-10-30, esdk-a2: four ESDK SDK helper scripts)
				int end = Lexer.Lexer.ConstructEnd(expr, i);
				var body = BacktickBody(end < 0 ? expr[(i + 1)..] : expr[(i + 1)..(end - 1)]);
				i = end < 0 ? expr.Length : end;
				var ast = new Parser.Parser(new Lexer.Lexer(body).Tokenize(), body).Parse();
				var v = RunSubstitution(ast);
				sb.Append(v.Length == 0 ? "0" : v);
				continue;
				}
			if (expr[i] == '$' && i + 1 < expr.Length)
				{
				// where each construct ends: Lexer.ConstructEnd, the one matcher (unclosed: to the end)
				int end = Lexer.Lexer.ConstructEnd(expr, i);
				bool closed = end >= 0;
				if (!closed) end = expr.Length;
				string Inner(int from, int closers) => expr[Math.Min(from, end)..Math.Max(Math.Min(from, end), closed ? end - closers : end)];
				if (expr[i + 1] == '{')
					{
					var v = ExpandBraceParam(Inner(i + 2, 1));
					i = end;
					sb.Append(v.Length == 0 ? "0" : v);
					continue;
					}
				if (expr[i + 1] == '(' && i + 2 < expr.Length && expr[i + 2] == '(')
					{
					// nested $(( )) : evaluate and splice the value
					var inner = Inner(i + 3, 2);
					i = end;
					sb.Append(EvalArithmetic(inner));
					continue;
					}
				if (expr[i + 1] == '(')
					{
					// $( ) inside arithmetic: run it and splice the output
					var body = Inner(i + 2, 1);
					i = end;
					var tokens = new Lexer.Lexer(body).Tokenize();
					var ast = new Parser.Parser(tokens, body).Parse();
					var v = RunSubstitution(ast);
					sb.Append(v.Length == 0 ? "0" : v);
					continue;
					}
				i++;
				int s0 = i;
				while (i < expr.Length && (char.IsLetterOrDigit(expr[i]) || expr[i] == '_')) i++;
				if (i == s0 && i < expr.Length && "#?$!@*".IndexOf(expr[i]) >= 0) i++;
				var val = GetChecked(expr[s0..i], dollarForm: true);
				sb.Append(val.Length == 0 ? "0" : val);
				}
			else
				sb.Append(expr[i++]);
			}
		return sb.ToString();
		}

	/// <summary>A backtick substitution's text as bash reads it: a backslash before `$`, a backtick or a backslash is
	/// dropped; any other stays.</summary>
	private static string BacktickBody(string s)
		{
		if (s.IndexOf('\\') < 0) return s;
		var sb = new System.Text.StringBuilder(s.Length);
		for (int k = 0; k < s.Length; k++)
			{
			if (s[k] == '\\' && k + 1 < s.Length && s[k + 1] is '$' or '`' or '\\') { sb.Append(s[++k]); continue; }
			sb.Append(s[k]);
			}
		return sb.ToString();
		}

	/// <summary>
	/// Expand an associative-array subscript: $name and ${...} undergo parameter
	/// expansion; everything else is kept literal (a bare word is a literal key,
	/// unlike an arithmetic indexed subscript).
	/// </summary>
	internal string ExpandSubscript(string s)
		{
		var sb = new System.Text.StringBuilder();
		int i = 0;
		while (i < s.Length)
			{
			// quotes as in a word (git-b3, 2026-11-10: ${P["a b"]} and ${P['c']} looked up a key WITH the quotes, so
			// read empty): '...' is literal, "..." is expanded inside, a backslash takes the next character
			if (s[i] == '\'' && s.IndexOf('\'', i + 1) is int q1 and > 0)
				{ sb.Append(s, i + 1, q1 - i - 1); i = q1 + 1; continue; }
			if (s[i] == '"' && Lexer.Lexer.ConstructEnd(s, i) is int q2 and > 0)
				{ sb.Append(ExpandSubscript(s[(i + 1)..(q2 - 1)])); i = q2; continue; }
			if (s[i] == '\\' && i + 1 < s.Length) { sb.Append(s[i + 1]); i += 2; continue; }
			// `cmd`, $(( )) and $( ), as in a word (daq-a1, 2026-11-12: `${M[$(lower "$k")]+x}` read a set element as unset,
			// the key being the literal text "(lower ...)"; every form, for an associative array only)
			if (s[i] == '`')
				{
				int end = Lexer.Lexer.ConstructEnd(s, i);
				var body = BacktickBody(end < 0 ? s[(i + 1)..] : s[(i + 1)..(end - 1)]);
				i = end < 0 ? s.Length : end;
				sb.Append(RunSubstitution(new Parser.Parser(new Lexer.Lexer(body).Tokenize(), body).Parse()));
				continue;
				}
			if (s[i] == '$' && i + 1 < s.Length && s[i + 1] == '(')
				{
				int end = Lexer.Lexer.ConstructEnd(s, i);
				bool closed = end >= 0;
				if (!closed) end = s.Length;
				bool arith = i + 2 < s.Length && s[i + 2] == '(';
				int from = Math.Min(i + (arith ? 3 : 2), end);
				var inner = s[from..Math.Max(from, closed ? end - (arith ? 2 : 1) : end)];
				i = end;
				sb.Append(arith ? EvalArithmetic(inner) : RunSubstitution(new Parser.Parser(new Lexer.Lexer(inner).Tokenize(), inner).Parse()));
				continue;
				}
			if (s[i] == '$' && i + 1 < s.Length && s[i + 1] == '{')
				{
				int end = Lexer.Lexer.ConstructEnd(s, i);   // the one matcher; unclosed: to the end
				bool closed = end >= 0;
				if (!closed) end = s.Length;
				sb.Append(ExpandBraceParam(s[(i + 2)..Math.Max(i + 2, closed ? end - 1 : end)]));
				i = end;
				}
			else if (s[i] == '$' && i + 1 < s.Length)
				{
				i++;
				int start = i;
				while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
				if (i == start && "#?$!@*-".IndexOf(s[i]) >= 0) i++;   // a special parameter ($#, $?, ...)
				sb.Append(GetChecked(s[start..i], dollarForm: true));
				}
			else
				sb.Append(s[i++]);
			}
		return sb.ToString();
		}

	// ── pattern helpers (for ${VAR#pat} etc.) ────────────────────────────────
	// Case always counts: bash applies nocasematch to case, [[ ]] and ${x/p/r}, not to # and % (bugs list 37,
	// 2026-12-03). `*LIT` and `LIT*` (LIT with no live pattern character) are one search, not a match per prefix or
	// suffix: `${f##*/}` was ~4x GNU, and `${s#*LIT}` over 1.4 MB ran for hours (2026-12-03). Every other pattern still
	// tries each prefix or suffix (quadratic, as GNU): matching spans instead of copies was measured no faster.

	private string StripPrefix(string val, string pat, bool greedy)
		{
		if (Glob.TryLiteral(pat, out var lit))   // no live pattern char (a quoted pattern arrives escaped)
			return val.StartsWith(lit, StringComparison.Ordinal) ? val[lit.Length..] : val;
		// the shortest prefix ending in LIT ends at its first occurrence, the longest at its last
		if (pat.Length > 1 && pat[0] == '*' && Glob.TryLiteral(pat[1..], out lit))
			{
			lit = Glob.Unmark(lit);   // as the regex reads a mark: its character
			int at = greedy ? val.LastIndexOf(lit, StringComparison.Ordinal) : val.IndexOf(lit, StringComparison.Ordinal);
			return at < 0 ? val : val[(at + lit.Length)..];
			}
		var re = Glob.ToRegex(pat);
		if (greedy)
			{
			for (int i = val.Length; i >= 0; i--)
				if (re.IsMatch(val[..i])) return val[i..];
			}
		else
			{
			for (int i = 0; i <= val.Length; i++)
				if (re.IsMatch(val[..i])) return val[i..];
			}
		return val;
		}

	private string StripSuffix(string val, string pat, bool greedy)
		{
		if (Glob.TryLiteral(pat, out var lit))   // no live pattern char (a quoted pattern arrives escaped)
			return val.EndsWith(lit, StringComparison.Ordinal) ? val[..^lit.Length] : val;
		// the shortest suffix starting with LIT starts at its last occurrence, the longest at its first (a last `*` that
		// is escaped, `a\*`, left the pattern all literal: the branch above took it)
		if (pat.Length > 1 && pat[^1] == '*' && Glob.TryLiteral(pat[..^1], out lit))
			{
			lit = Glob.Unmark(lit);
			int at = greedy ? val.IndexOf(lit, StringComparison.Ordinal) : val.LastIndexOf(lit, StringComparison.Ordinal);
			return at < 0 ? val : val[..at];
			}
		var re = Glob.ToRegex(pat);
		if (greedy)
			{
			for (int i = 0; i <= val.Length; i++)
				if (re.IsMatch(val[i..])) return val[..i];
			}
		else
			{
			for (int i = val.Length; i >= 0; i--)
				if (re.IsMatch(val[i..])) return val[..i];
			}
		return val;
		}
	}
