namespace Bash.Evaluator;

/// <summary>Who a path is handed to, which decides its shape (<see cref="csPath"/>).</summary>
internal enum PathTarget
	{
	/// <summary>A Windows program: Windows form, forward slashes (`C:/x`).</summary>
	Windows,
	/// <summary>An MSYS program, or this shell run again: as typed (it reads `/c/x` itself).</summary>
	Msys,
	/// <summary>A Linux program through WSL (wsl.exe's command, the fallback chain's WSL step): Linux form (`/mnt/c/x`).</summary>
	Linux,
	}

/// <summary>
/// A path in C#Bash's own shape, and every rule that maps that shape to another. The architect, 2026-11-30: "c#bash has
/// it's own notion of path shape, mapping that shape to a 'target' shape should be one function/method somewhere - not
/// scattered piecemeal through the code", and "this is c# shouldn't it be a 'CSPath' class that handles paths
/// everywhere?"; the name `csPath` is his (it breaks the PascalCase rule on purpose; the compiler reserves only
/// all-lowercase type names, CS8981). The shape: forward slashes; `/c/x` a drive's folder; `/tmp` the one temp folder
/// (<see cref="ShellEnvironment.TempFolder"/>); `C:/x`, `//host/share/x` and relative paths as they are.
/// A path the code KNOWS is one (a builtin's operand, the cwd, a .NET result) is a csPath: <see cref="Of"/> or
/// <see cref="FromNative"/>, then the form its user needs (<see cref="ForFiles"/>, <see cref="Form"/>). An argument or a
/// variable's value is not a path but may hold some: <see cref="InArgument"/> and <see cref="InValue"/> find them
/// (a guess by form, so a bare `cmd /c` stays), normalize each to the native form above, and give it the target's shape.
/// A readonly struct around the string: no allocation per path.
/// </summary>
internal readonly struct csPath
	{
	/// <summary>The path as the shell holds it.</summary>
	public string Shell { get; }

	private csPath(string shell) => Shell = shell;

	/// <summary>A word the code knows is a path, as the shell holds it.</summary>
	public static csPath Of(string shell) => new(shell);

	public override string ToString() => Shell;

	// ── C#Bash's own file access ──────────────────────────────────────────────

	/// <summary>
	/// Translate a shell-side path to the form the filesystem APIs get. SYMMETRIC with
	/// <see cref="FromNative"/> (ratified 2026-09-12): the shell's path form is FORWARD SLASH
	/// in both directions, so a path that goes out through `pwd` and comes back in as an
	/// argument is the same string. A `~` is a name (the shell expands an unquoted one); `/c/x` (MSYS drive form) →
	/// `C:/x`; `/tmp[/x]` → the temp dir; and any backslashes in the input are normalized to
	/// forward slashes. .NET's file APIs accept forward slashes everywhere, so nothing needs the
	/// backslash form. `/dev/...` is left alone (the redirect layer interprets it). The general
	/// Unix root mapping (`/usr`, `/etc`) is deferred — see DECISIONS.md.
	/// </summary>
	public string ForFiles => FileByDeviceName(ShellEnvironment.AgainstActiveCwd(FormOf(Shell)));

	/// <summary>A path whose final name is a Windows device name (nul, con, aux.txt, com1) and which has a folder part
	/// (`d/nul`, `./nul`, `C:/x/aux.txt`) is that FILE, by its extended path, as under Git Bash: MSYS trees hold such files
	/// (Git for Windows' dev/nul). A bare name (`nul`, `> nul`, `2>nul`) stays the device, as Windows means it, so it never
	/// leaves a file Windows' own tools cannot delete (the architect's ruling, 2026-11-07, on Claude's recommendation).
	/// Until then every such path was the device: `cat d/nul` printed nothing, `cp x d/nul` wrote nowhere.</summary>
	private static string FileByDeviceName(string p)
		{
		int cut = Math.Max(p.LastIndexOf('/'), p.LastIndexOf('\\'));
		if (cut < 0 && !(p.Length > 2 && p[1] == ':')) return p;   // no folder part: the device
		var name = cut >= 0 ? p[(cut + 1)..] : p[2..];
		return name.Length > 0 && ShellFile.IsDeviceName(name) && !p.StartsWith("/dev/", StringComparison.Ordinal)
			? ShellFile.Extended(p) : p;
		}

	/// <summary><paramref name="p"/> made full against the directory <paramref name="cwd"/> (fully qualified, shell form):
	/// relative as joined; `\x` on cwd's drive; `C:x` in cwd when cwd is on C:, else in C:'s own current directory. A
	/// pipeline stage or job resolved `\x` and `C:x` against the PROCESS cwd's drive (2026-10-17).</summary>
	internal static string FullAgainst(string p, string cwd)
		{
		if (Path.IsPathFullyQualified(p)) return p;
		if (p.Length >= 2 && p[1] == ':')
			return cwd.Length >= 2 && cwd[1] == ':' && char.ToUpperInvariant(cwd[0]) == char.ToUpperInvariant(p[0])
				? Path.GetFullPath(Path.Join(cwd, p[2..])) : Path.GetFullPath(p);
		if (p.Length > 0 && p[0] is '\\' or '/')
			return Path.GetFullPath(Path.Join(Path.GetPathRoot(cwd) ?? "", p.TrimStart('\\', '/')));
		return Path.GetFullPath(Path.Join(cwd, p));
		}

	// ── an argument or a value: FIND the paths in it, give each the target's shape ──

	/// <summary>The path shape <paramref name="program"/> takes in its arguments, picked once per child: an MSYS program
	/// (<paramref name="msys"/>) reads `/c/x` itself; wsl.exe hands its command to Linux, unless its first argument is one
	/// of its own management options (`--import`, `--export`, `--mount`, `-l`...), whose paths are wsl.exe's, a Windows
	/// program's (the architect, 2026-11-30: "c#bash must map all paths to be 'target appropriate'").</summary>
	public static PathTarget TargetOf(string program, bool msys, IReadOnlyList<string> args)
		{
		if (msys) return PathTarget.Msys;
		if (!Path.GetFileName(program).Equals("wsl.exe", StringComparison.OrdinalIgnoreCase)) return PathTarget.Windows;
		return args.Count > 0 && args[0].StartsWith('-') && Array.IndexOf(WslLaunchOptions, args[0]) < 0 ? PathTarget.Windows : PathTarget.Linux;
		}

	/// <summary>wsl.exe's options for running a Linux command (`wsl --help`, "Arguments for running Linux binaries");
	/// any other leading option is one of its own management commands.</summary>
	private static readonly string[] WslLaunchOptions =
		["--", "-e", "--exec", "--shell-type", "--cd", "-d", "--distribution", "--distribution-id", "-u", "--user", "--system"];

	/// <summary>An argument for a program of <paramref name="target"/>, each path in it in that target's shape (<see
	/// cref="Found"/>); left as typed when it starts with one of <paramref name="excluded"/> (Git Bash's MSYS2_ARG_CONV_EXCL
	/// prefixes). Until 2026-10-10 every argument reached a Windows program verbatim, so `git -C /f/repo` failed while the
	/// shell's own `cd /f/repo` worked (the architect: "your recommendation is good").</summary>
	public static string InArgument(string arg, PathTarget target, string[]? excluded = null)
		{
		if (target == PathTarget.Msys) return arg;
		if (excluded is not null && Array.Exists(excluded, p => p.Length > 0 && arg.StartsWith(p, StringComparison.Ordinal))) return arg;
		return Found(arg, target);
		}

	/// <summary>An environment value for a program of <paramref name="target"/>: a Windows program's as Git Bash hands
	/// it over; a Linux program's the same, since wsl.exe, a Windows program, hands it on (WSLENV's `/p` names it gives
	/// Linux form themselves; the architect, 2026-11-30, "yes"); an MSYS program's as it is.</summary>
	public static string InValue(string value, PathTarget target) =>
		target == PathTarget.Msys ? value : Found(value, PathTarget.Windows);

	/// <summary>
	/// An argument or an environment value as a Windows program gets it (first measured against Git Bash 4.4.23; since
	/// 2026-12-03 the architect's order decides: accept, normalize to native form, apply the target's form): an MSYS-form
	/// path at the START becomes Windows form, `/c/x` → `C:/x` and `/c/x\y` → `C:/x/y` (any letter: no test that the
	/// drive exists, so a sed address `/a/d` becomes `A:/d`, opted out by MSYS_NO_PATHCONV or MSYS2_ARG_CONV_EXCL), `/tmp/x`
	/// and `/tmp\x` → the temp directory, a list of such paths `/c/x:/f/y` → `C:/x;F:/y`; and the same INSIDE it, after
	/// the first `=` (`--file=/c/x`, `a=b=/c/x`, recursively) and after `-` and one letter (`-I/c/x`), each part as a whole
	/// argument would be. Left as typed: anything holding `;` (a Windows list already: Git Bash converts none of it), an
	/// `=` in one holding `://` or starting with a drive (`http://h/a=/c/x`, `C:/a=/c/x`), a bare `/c` (`cmd /c`) or `/`
	/// anywhere. Slashes stay forward (Git Bash writes a list with `\`). `//x` is Git Bash's escape for a Windows switch
	/// (<see cref="DoubleSlash"/>): `cmd //c` runs `cmd /c`. `~` the shell expands before. Until 2026-11-07 only the start
	/// was converted (`--file=/c/x` reached the program as typed) and `/c/x;/f/y` had its first item converted alone.
	/// For a Linux program (<see cref="PathTarget.Linux"/>) the same paths are found, and C#Bash's own `C:/x` too, each in
	/// Linux form (the architect, 2026-11-30): `/c/x` and `C:/x` as `/mnt/c/x`, `/tmp/x` as the one temp folder's
	/// `/mnt/...` form, `/c/x:/f/y` as `/mnt/c/x:/mnt/f/y`; `/dev/null` and `//x` stay (Linux has the one; the other is a
	/// Windows switch's escape). Until then the WSL step gave only `C:/x` Linux form and wsl.exe got Windows form.
	/// </summary>
	private static string Found(string arg, PathTarget t)
		{
		// /dev/null for a Windows program is `nul`: the whole argument, after `=`, or after a one-letter option, as Git Bash
		// (measured 2026-11-05: `nul`, `--out=nul`, `-onul`; `x/dev/null` stays). It was passed as typed, a path that does
		// not exist: `curl -o /dev/null` exited 23, a write error.
		if (arg.EndsWith("/dev/null", StringComparison.Ordinal))
			{
			var head = arg[..^9];
			if (head.Length == 0 || head[^1] == '=' || (head.Length == 2 && head[0] == '-' && char.IsAsciiLetter(head[1])))
				return t == PathTarget.Linux ? arg : head + "nul";
			}
		if (arg.Contains(';')) return arg;
		if (arg.Length >= 2 && arg[0] == '/') return StartConverted(arg, t);
		bool drive = IsDriveRooted(arg);
		if (drive && t == PathTarget.Linux) return LinuxForm(arg);
		int eq = arg.IndexOf('=');
		if (eq >= 0)
			{
			if (arg.Contains("://", StringComparison.Ordinal) || drive)
				return arg;
			var value = arg[(eq + 1)..];
			var converted = Found(value, t);
			return ReferenceEquals(converted, value) ? arg : arg[..(eq + 1)] + converted;
			}
		if (arg.Length >= 4 && arg[0] == '-' && char.IsAsciiLetter(arg[1]) && arg[2] == '/')
			{
			var value = arg[2..];
			var converted = StartConverted(value, t);
			return ReferenceEquals(converted, value) ? arg : arg[..2] + converted;
			}
		return arg;
		}

	/// <summary>An argument starting with `/`, its MSYS-form path in <paramref name="t"/>'s form (see <see cref="Found"/>).</summary>
	private static string StartConverted(string arg, PathTarget t)
		{
		if (arg.Length < 2) return arg;
		if (arg[1] == '/') return t == PathTarget.Linux ? arg : DoubleSlash(arg);
		// a colon: a PATH-style list when every piece is a /-rooted path, converted whole, `/c/x:/f/y` -> `C:/x;F:/y`
		// (each piece as a lone argument would be); with any other piece the argument is left as typed (`/c/x:rel`,
		// `/c/x:`, `/c/x::/f/y`, `/c/x/a:b`). Both as Git Bash, measured 2026-10-31, slashes forward. Until then only the
		// start was converted: `C:/Windows:/f/Tools`.
		if (arg.Contains(':'))
			{
			var pieces = arg.Split(':');
			return Array.TrueForAll(pieces, p => p.Length > 0 && p[0] == '/')
				? string.Join(t == PathTarget.Linux ? ":" : ";", pieces.Select(p => Found(p, t)))
				: arg;
			}
		if (arg.Length < 3) return arg;
		// ACCEPT by form alone: `/c/...` or `/c\...` (no test that the drive exists: the architect, 2026-12-03), `/tmp`,
		// `/tmp/...`, `/tmp\...`; then NORMALIZE whole to C#Bash's native form ("_any_ path accepted by csPath is
		// normalized to c#bash native form. END OF STORY"), `/c/x\y` -> `C:/x/y`; then APPLY the target's form. Until
		// then a drive had to exist and the rest stayed as typed (`C:/x\y`), as Git Bash.
		bool drive = char.IsAsciiLetter(arg[1]) && arg[2] is '/' or '\\';
		bool temp = arg == "/tmp" || (arg.Length > 4 && arg.StartsWith("/tmp", StringComparison.Ordinal) && arg[4] is '/' or '\\');
		if (!drive && !temp) return arg;
		var native = FormOf(arg);
		return t == PathTarget.Linux && IsDriveRooted(native) ? LinuxForm(native) : native;
		}

	/// <summary>A Windows-rooted path: a drive letter, `:` and a slash (`C:/x`, `C:\x`).</summary>
	private static bool IsDriveRooted(string p) => p.Length >= 3 && char.IsAsciiLetter(p[0]) && p[1] == ':' && p[2] is '/' or '\\';

	/// <summary>A Windows-rooted path as WSL mounts it: `C:/x` and `C:\x` as `/mnt/c/x`.</summary>
	private static string LinuxForm(string p) => "/mnt/" + char.ToLowerInvariant(p[0]) + "/" + p[3..].Replace('\\', '/');

	/// <summary>
	/// An argument starting `//`, as Git Bash hands it to a Windows program: one leading `/` goes and every
	/// `\` becomes `/` (`//c` → `/c`, `//a\b` → `/a/b`, `///x` → `//x`, `//` → `/`); exactly two slashes with
	/// another `/` later is a UNC path and keeps both (`//host/share/x`; a `\` still becomes `/`); an argument
	/// holding a glob or quote character (<c>* ? [ ] " '</c> or a backquote) is left alone. Measured against Git
	/// Bash 2026-10-13. Until then `//c` reached the program as typed, so `cmd //c …` started an interactive
	/// cmd that waited on standard input.
	/// </summary>
	private static string DoubleSlash(string arg)
		{
		if (arg.IndexOfAny(['*', '?', '[', ']', '"', '\'', '`']) >= 0) return arg;
		bool unc = arg.Length > 2 && arg[2] != '/' && arg.IndexOf('/', 2) > 0;
		return (unc ? arg : arg[1..]).Replace('\\', '/');
		}

	/// <summary>The path's form only (`~`, `/c/x`, `/tmp`, slashes), never resolved against a cwd: for a path that
	/// is relative to something else, such as a symlink's target (relative to the link's folder).</summary>
	public string Form => FormOf(Shell);

	private static string FormOf(string path)
		{
		if (path.Length == 0) return path;

		// A `~` here is a name, as in bash: the shell expands an unquoted one before (TildeHome). Until 2026-10-19 it was
		// the profile, whatever $HOME said: `d='~'; mkdir "$d"` said "File exists", `echo x > "$d/f"` wrote into the
		// profile, and `rm -rf "$d"` would have aimed at it (red team F5).

		if (Path.DirectorySeparatorChar != '\\') return path;

		if (path.StartsWith("/dev/", StringComparison.Ordinal)) return path;

		// /c, /c/, /c/Users/...  (drive letter, any case) → C:/Users/...
		if (path.Length >= 2 && path[0] == '/' && char.IsAsciiLetter(path[1])
		    && (path.Length == 2 || path[2] is '/' or '\\'))
			{
			var drive = char.ToUpperInvariant(path[1]) + ":/";
			return path.Length <= 3 ? drive : drive + csPath.FromNative(path[3..]).Shell;
			}

		// /tmp, /tmp/...
		if (path == "/tmp" || path.StartsWith("/tmp/", StringComparison.Ordinal) || path.StartsWith("/tmp\\", StringComparison.Ordinal))
			{
			var temp = csPath.FromNative(ShellEnvironment.TempFolder).Shell;
			return path.Length == 4 ? temp : temp + "/" + csPath.FromNative(path[5..]).Shell;
			}

		return csPath.FromNative(path).Shell;
		}

	/// <summary>
	/// Convert a native Windows path into the forward-slash form the SHELL LANGUAGE is safe with,
	/// for any path the shell hands back to a script (`pwd`, `$PWD`, `dirs`, `mktemp -d`,
	/// `realpath`, `readlink`). Ratified 2026-09-11 by the architect, refining decision 3 of
	/// 2026-09-04 (which said "native Windows form" on the strength of Claude Code's cwd
	/// read-back alone):
	///
	/// backslash is an ESCAPE CHARACTER in bash, so `PWD=E:\Claude\Installer` is a value the
	/// shell's own operations misread — `${p#pat}`, globs, `[[ ]]`, `case` and every later
	/// expansion treat those backslashes as escapes. `E:/Claude/Installer` is equally valid to
	/// every Windows API and native tool, and contains no escape characters, so it satisfies both
	/// sides. `\\host\share\x` becomes `//host/share/x` (the leading pair is preserved by the
	/// straight character swap), and a bare root `E:\` becomes `E:/`.
	/// </summary>
	public static csPath FromNative(string native) => new(native.Replace('\\', '/'));

	// ── PATH lists ───────────────────────────────────────────────────────────

	/// <summary>A `;` PATH list without its empty entries (`;;`, a leading or trailing `;`), order kept; the same
	/// string when it has none. Windows takes an empty entry as the current directory (2026-10-17).</summary>
	public static string WithoutEmptyEntries(string path)
		{
		if (!path.Contains(";;") && !path.StartsWith(';') && !path.EndsWith(';')) return path;
		return string.Join(';', path.Split(';', StringSplitOptions.RemoveEmptyEntries));
		}

	// PATH has two forms (the architect, 2026-10-31: "two paths is the right thing"; DECISIONS "GO: $PATH has two
	// forms"). INSIDE the shell, $PATH is GNU/MSYS form, `/c/x:/f/y`, so `IFS=:` and the other POSIX idioms work; the
	// colon forces the MSYS root, since `C:/x` holds one. At every EXIT (this process's environment, a child's) it is
	// Windows form with forward slashes, `C:/x;F:/y`: never a backslash (eliminating it is why C#Bash exists), never an
	// empty entry (Windows takes one as the current directory). Until then $PATH read in Windows form, `;`-separated.

	/// <summary>Any PATH value in the shell's form, `/c/x:/f/y`: Windows (`C:\x;F:\y`, either slash), MSYS, or both
	/// mixed (the POSIX idioms PATH="$PATH:DIR" and PATH="DIR:$PATH" with a Windows DIR or list). Empty entries are
	/// kept, as given (RULED 2026-10-17); an entry holding a newline (a profile's echo leaking into a captured PATH)
	/// is dropped.</summary>
	internal static string ShellList(string value)
		{
		var entries = ListEntries(value, keepEmpty: true);
		var sb = new System.Text.StringBuilder(value.Length);
		bool first = true;
		foreach (var e in entries)
			{
			if (e.Contains('\n')) continue;
			if (!first) sb.Append(':');
			sb.Append(ShellEntry(e));
			first = false;
			}
		return sb.ToString();
		}

	/// <summary>The entries of a PATH in either form, or both mixed, each as written: split at every `;` and at every
	/// colon that is not a drive's (a letter starting the piece, then `/`, `\` or the end). Empty entries only on
	/// request: no lookup searches one (Windows would take it as the current directory).</summary>
	internal static List<string> ListEntries(string value, bool keepEmpty = false)
		{
		var dirs = new List<string>();
		foreach (var entry in value.Split(';'))
			foreach (var p in SplitPathColons(entry))
				if (keepEmpty || p.Length > 0) dirs.Add(p);
		return dirs;
		}

	/// <summary>One PATH entry in the shell's form: `C:\x\` or `C:/x` as `/c/x`, `C:` as `/c`; `\\host\share` as
	/// `//host/share`; MSYS and relative entries as written, slashes forward; a trailing slash dropped. A one-letter
	/// relative entry is written `./A`: `A:/c/x` reads as drive A's `/c/x` (a drive must win there: the shell's own
	/// paths are `C:/x`, as in PATH="$HOME/bin:$PATH"), so `A;C:/x` would have come back as one entry.</summary>
	private static string ShellEntry(string e)
		{
		if (e.Length >= 2 && char.IsAsciiLetter(e[0]) && e[1] == ':' && (e.Length == 2 || e[2] is '/' or '\\'))
			{
			var rest = e[2..].Replace('\\', '/').TrimEnd('/');
			return "/" + char.ToLowerInvariant(e[0]) + rest;
			}
		var fwd = e.Replace('\\', '/');
		fwd = fwd.Length > 1 ? fwd.TrimEnd('/') : fwd;
		return fwd.Length == 1 && char.IsAsciiLetter(fwd[0]) ? "./" + fwd : fwd;
		}

	/// <summary>The PATH a Windows program is given, from a PATH in either form: `C:/x;F:/y`, each entry's form
	/// translated (<see cref="Form"/>: forward slashes, `/c/x` as `C:/x`), empty entries left out.</summary>
	internal static string WindowsList(string value) =>
		string.Join(";", ListEntries(value).Select(FormOf));

	private static List<string> SplitPathColons(string entry)
		{
		var pieces = new List<string>();
		int start = 0;
		for (int i = 0; i < entry.Length; i++)
			{
			if (entry[i] != ':') continue;
			if (i - start == 1 && char.IsAsciiLetter(entry[start]) && (i + 1 == entry.Length || entry[i + 1] is '/' or '\\')) continue;   // a drive's
			pieces.Add(entry[start..i]);
			start = i + 1;
			}
		pieces.Add(entry[start..]);
		return pieces;
		}
	}
