using Microsoft.Win32.SafeHandles;
using System.Diagnostics;
using Bash.Parser;

namespace Bash.Evaluator;

/// <summary>
/// Walks the AST and executes it.
/// Returns the exit code of the last command executed.
/// </summary>
public sealed class Evaluator
	{
	private readonly ShellEnvironment _env;
	private readonly Builtins _builtins;
	private readonly WordExpander _expander;
	public  readonly ShellOptions Options = new();

	// User-defined functions: name → definition (body + verbatim source for declare -f)
	private readonly Dictionary<string, FunctionDef> _functions = new(StringComparer.Ordinal);

	/// <summary>Alias table (`alias`/`unalias`); expanded only under `shopt -s expand_aliases`.</summary>
	public Dictionary<string, string> Aliases { get; } = new(StringComparer.Ordinal);

	/// <summary>The shell environment (exposed for the line editor / completion).</summary>
	public ShellEnvironment Env => _env;

	/// <summary>The word expander (arithmetic, patterns) for builtins that need it.</summary>
	public WordExpander Expander => _expander;

	/// <summary>Names of currently-defined functions (for tab completion).</summary>
	public IEnumerable<string> FunctionNames => _functions.Keys;
	public FunctionDef? GetFunction(string name) => _functions.TryGetValue(name, out var f) ? f : null;
	public bool RemoveFunction(string name)
		{
		if (!_functions.ContainsKey(name)) return false;
		SaveFunctionsForSubshell();
		_exportedFunctions.Remove(name);
		return _functions.Remove(name);
		}
	public bool HasFunction(string name) => _functions.ContainsKey(name);

	/// <summary>Functions exported (`export -f`, `declare -fx`): every external child gets them as bash passes them,
	/// `BASH_FUNC_name%%=() { ... }`, and a C#Bash child imports them (<see cref="ImportFunctions"/>), as does a script run
	/// in-process. `export -f` was accepted and did nothing: a child said "command not found" (red team, 2026-10-19).</summary>
	private readonly HashSet<string> _exportedFunctions = new(StringComparer.Ordinal);
	public void ExportFunction(string name, bool on) { if (on) _exportedFunctions.Add(name); else _exportedFunctions.Remove(name); }
	public bool IsFunctionExported(string name) => _exportedFunctions.Contains(name);

	/// <summary>The exported functions as environment variables, as a child gets them.</summary>
	public IEnumerable<(string Name, string Value)> ExportedFunctionVars() =>
		_exportedFunctions.Where(_functions.ContainsKey).Select(n => ("BASH_FUNC_" + n + "%%", ExportedFunctionValue(_functions[n])));

	/// <summary>A function as bash passes it in the environment: `() { body }`, under BASH_FUNC_name%%.</summary>
	private static string ExportedFunctionValue(FunctionDef fd)
		{
		var text = CommandPrinter.Function(fd);
		int i = text.IndexOf("()", StringComparison.Ordinal);
		var rest = i < 0 ? text : text[(i + 2)..].TrimStart();
		return "() " + (rest.StartsWith('{') ? rest : "{ " + rest + "\n}");
		}

	/// <summary>Import the functions this shell's environment carries (`BASH_FUNC_name%%=() { ... }`), exported; the
	/// variable goes either way. The value must parse to exactly that one function definition and nothing after it
	/// (bash's rule since Shellshock, CVE-2014-6271): anything else is dropped, never run.</summary>
	public void ImportFunctions()
		{
		foreach (var (name, value) in _env.GetExportedVars().ToList())
			{
			if (!name.StartsWith("BASH_FUNC_", StringComparison.Ordinal) || !name.EndsWith("%%", StringComparison.Ordinal)) continue;
			_env.Unset(name);
			var fname = name["BASH_FUNC_".Length..^2];
			if (fname.Length == 0 || !value.StartsWith("() {", StringComparison.Ordinal)) continue;
			var text = fname + " " + value;
			try
				{
				var parser = new Parser.Parser(new Lexer.Lexer(text), text);
				if (parser.ParseNext() is { } node && SingleFunction(node) is { } fd && fd.Name == fname && parser.ParseNext() is null)
					{
					_functions[fname] = fd with { DefinedIn = "environment" };
					_exportedFunctions.Add(fname);
					}
				}
			catch (Exception) { }   // not a function definition: dropped, never run
			}

		static FunctionDef? SingleFunction(Node n) => n switch
			{
			FunctionDef fd => fd,
			Pipeline { Commands.Count: 1, Negated: false } p => SingleFunction(p.Commands[0].Command),
			List { Items.Count: 1 } l when l.Items[0].Op is null or ListOperator.Sequential => SingleFunction(l.Items[0].Pipeline),
			_ => null,
			};
		}

	// ── isolation for in-process subshells ────────────────────────────────────
	// `( )`, `$( )` and `<( )` run on this interpreter with the variables snapshotted
	// (ShellEnvironment.TakeSnapshot). Everything else a subshell changes must vanish with it too,
	// as in bash: functions (a `rev` defined in one `$( )` replaced the utility for the rest of the
	// script, rev 109), options and shopts (`( set -e )` left -e on), traps and aliases.
	// Options are saved by value on entry (a few field reads). The tables are copy-on-write: saved
	// only on the first change inside a level, so a `$( )` that changes none allocates nothing.
	private int _subshellDepth;
	// $BASH_SUBSHELL is this plus the copies' levels: a background job's copy adds one, a pipeline stage's adds one unless
	// the stage is one simple command or a `( )`, which adds its own (bash's: `true | echo $BASH_SUBSHELL` is 0,
	// `true | { echo ...; }` and `true | ( echo ... )` 1; a function called as a stage is 1 there, 0 here)
	private int _subshellBase;

	private sealed class SavedTables
		{
		public int Depth;
		public Dictionary<string, FunctionDef>? Functions;
		public Dictionary<string, string>? Traps, Aliases;
		public bool ExitTrapSet;   // the subshell set its own EXIT trap: it fires as the subshell ends
		}
	private readonly Stack<SavedTables> _savedTables = new();

	internal readonly struct SubshellMark
		{
		internal readonly int Depth;
		internal readonly ShellOptions.State Options;
		internal readonly int PermanentScopes;   // `exec` redirects that were in place when it started
		internal readonly object Token;          // the enclosing shell's ShellToken, back when it ends
		internal readonly string[] Exported;     // its exported functions: `( export -f f )` must not export f outside
		internal readonly bool ErrDormant;       // the enclosing shell's _errDormant, back when it ends
		internal SubshellMark(int depth, ShellOptions.State options, int permanentScopes, object token, string[] exported, bool errDormant) { Depth = depth; Options = options; PermanentScopes = permanentScopes; Token = token; Exported = exported; ErrDormant = errDormant; }
		}

	/// <summary>This shell instance: the evaluator, or the in-process subshell it is running (a new token each
	/// <see cref="EnterSubshell"/>). A stream a redirect opens belongs to it, and `n&gt;&amp;-` closes a stream only in the
	/// shell that opened it (<see cref="RedirectScope.TrackFd"/>).</summary>
	internal object ShellToken { get; private set; } = new();

	/// <summary>Enter an in-process subshell. Pair with <see cref="SubshellExitTrap"/> (while its
	/// output is still redirected), <see cref="DropSubshellRedirects"/>, and then <see cref="LeaveSubshell"/>.</summary>
	internal SubshellMark EnterSubshell()
		{
		var mark = new SubshellMark(++_subshellDepth, Options.Save(), _permanentScopes.Count, ShellToken,
		                            _exportedFunctions.Count == 0 ? [] : [.. _exportedFunctions], _errDormant);
		ShellToken = new object();
		if (!Options.ErrTrace) _errDormant = true;   // `( )`, `$( )`, `<( )` keep ERR only with -E (bugs list 46)
		return mark;
		}

	/// <summary>Undo the `exec` redirects the subshell <paramref name="mark"/> made: they are its own. `( exec > f );
	/// echo after` sent "after", and everything after it, into f (2026-10-17). Called after its EXIT trap, which still
	/// runs inside them, and before its own redirects come off.</summary>
	internal void DropSubshellRedirects(SubshellMark mark)
		{
		for (int i = _permanentScopes.Count - 1; i >= mark.PermanentScopes; i--)
			{
			try { _permanentScopes[i].Dispose(); } catch { }
			_permanentScopes.RemoveAt(i);
			}
		}

	/// <summary>Run the EXIT trap the subshell <paramref name="mark"/> set for itself, if any.
	/// An `exit` inside the trap propagates, as it would from the subshell's last command.</summary>
	internal void SubshellExitTrap(SubshellMark mark)
		{
		if (_savedTables.TryPeek(out var top) && top.Depth == mark.Depth && top.ExitTrapSet
		    && _traps.TryGetValue("EXIT", out var cmd) && cmd.Length > 0)
			{
			top.ExitTrapSet = false;   // once
			RunTrap(cmd);
			}
		}

	/// <summary>Leave the subshell <paramref name="mark"/>: put back the options it started with
	/// and every table it changed.</summary>
	internal void LeaveSubshell(SubshellMark mark)
		{
		if (_savedTables.TryPeek(out var top) && top.Depth == mark.Depth)
			{
			_savedTables.Pop();
			if (top.Functions is not null) Refill(_functions, top.Functions);
			if (top.Traps is not null)     Refill(_traps, top.Traps);
			if (top.Aliases is not null)   Refill(Aliases, top.Aliases);
			}
		Options.Restore(mark.Options);
		_errDormant = mark.ErrDormant;
		_subshellDepth = mark.Depth - 1;
		ShellToken = mark.Token;
		if (_exportedFunctions.Count > 0 || mark.Exported.Length > 0) { _exportedFunctions.Clear(); _exportedFunctions.UnionWith(mark.Exported); }

		static void Refill<T>(Dictionary<string, T> table, Dictionary<string, T> saved)
			{
			table.Clear();
			foreach (var kv in saved) table[kv.Key] = kv.Value;
			}
		}

	private SavedTables? TablesForThisLevel()
		{
		if (_subshellDepth == 0) return null;
		if (_savedTables.TryPeek(out var top) && top.Depth == _subshellDepth) return top;
		var s = new SavedTables { Depth = _subshellDepth };
		_savedTables.Push(s);
		return s;
		}

	private void SaveFunctionsForSubshell()
		{
		if (TablesForThisLevel() is { } s) s.Functions ??= new(_functions, StringComparer.Ordinal);
		}

	/// <summary>Call before the `alias`/`unalias` builtins change <see cref="Aliases"/>.</summary>
	internal void SaveAliasesForSubshell()
		{
		if (TablesForThisLevel() is { } s) s.Aliases ??= new(Aliases, StringComparer.Ordinal);
		}

	private void SaveTrapsForSubshell(string sig)
		{
		if (TablesForThisLevel() is not { } s) return;
		s.Traps ??= new(_traps, StringComparer.Ordinal);
		if (sig == "EXIT") s.ExitTrapSet = true;
		}

	public static readonly HashSet<string> Keywords =
		["if", "then", "else", "elif", "fi", "for", "while", "until", "do", "done", "case", "esac",
		 "in", "function", "select", "time", "{", "}", "[[", "]]", "!", "coproc"];

	// The call stack behind $FUNCNAME, $BASH_SOURCE and $BASH_LINENO, innermost first, as in bash
	// (measured against bash 5.1, 2026-10-10): a function call pushes (its name, the file it was
	// defined in, the line it was called from), `source` pushes ("source", the file, the line), and
	// a script file has a bottom frame ("main", the script, 0); -c and stdin have none. FUNCNAME
	// exists only while a function runs. Until 2026-10-10 there were two lists that drifted: a
	// `source` dropped the script from BASH_SOURCE, and inside a function BASH_SOURCE was empty.
	private readonly record struct Frame(string Func, string File, int CallLine);
	private readonly List<Frame> _frames = [];
	private int _functionDepth;   // the function frames on _frames

	/// <summary>Where a function defined outside any file was defined (its BASH_SOURCE entry):
	/// "environment" under -c, whose string bash parses before it is initialized; else "main".</summary>
	public string TopLevelSource { get; set; } = "main";

	/// <summary>bash's prefix for an error message (error.c, error_prolog): `name: line N: ` in a
	/// non-interactive shell, the name being BASH_SOURCE[0], else $0 (so a function's errors name
	/// the file it was defined in); `bash: ` in an interactive one. Until 2026-10-10 every message
	/// said `bash: `.</summary>
	public string ErrorPrefix
		{
		get
			{
			if (Options.Interactive) return "bash: ";
			int line = _env.CurrentLine;
			return line > 0 ? $"{ErrorName}: line {line}: " : $"{ErrorName}: ";
			}
		}

	/// <summary><see cref="ErrorPrefix"/> of the shell this thread runs, for static code.</summary>
	internal static string CurrentErrorPrefix => ShellEnvironment.Active?.ErrorPrefixProvider?.Invoke() ?? "bash: ";

	private string ErrorName
		{
		get
			{
			string name = _frames.Count > 0 ? _frames[0].File : _env.Get("0");
			return name.Length > 0 ? name : "bash";
			}
		}

	/// <summary>A syntax error's prefix (parse.y, parser_error): the input's name follows when it is
	/// not the error name: `script: line N: `, `script: eval: line N: `, `bash: -c: line N: `.</summary>
	private string SyntaxPrefix(string origin, int line)
		{
		if (Options.Interactive) return "bash: ";
		string name = ErrorName;
		return name == origin ? $"{name}: line {line}: " : $"{name}: {origin}: line {line}: ";
		}

	// Text parsed apart from its file -- an eval string, a $( ) or backquote body, a ${x:-word}
	// word -- numbers its lines from 1, and while it runs this base is added, so its lines continue
	// the line of the command that runs it, as in bash: an `eval` on line 7 runs its second line as
	// line 8, a $( ) in a heredoc whose `cat <<EOF` is on line 4 runs on line 4. 0 for a file's own
	// lines (a script, a sourced file). A function runs under the base it was defined under. Until
	// 2026-10-10 such text restarted at line 1, and a $( ) left the caller's $LINENO at its own.
	private int _lineBase;

	/// <summary>Number the text about to run from the current line; returns the base to restore.</summary>
	public int EnterLineBase() { int old = _lineBase; _lineBase = Math.Max(_env.CurrentLine - 1, 0); return old; }
	public void LeaveLineBase(int old) => _lineBase = old;

	/// <summary>`eval`: the string runs as part of the current line's command.</summary>
	public int RunEval(string src)
		{
		int old = EnterLineBase();
		// set -x traces what eval runs one level deeper, as bash (`++ echo ev`; nested `+++`); it showed `+` (red team F11)
		XtraceDepth++;
		// a syntax error is status 2, as anywhere else (bash 5.1, measured 2026-10-11: 14 kinds); only an
		// unclosed array literal is 1, which its ParseException carries. It was 1 for all of them.
		try { return RunString(src, origin: "eval"); }
		finally { XtraceDepth--; LeaveLineBase(old); }
		}

	/// <summary>A script file's bottom frame ("main", the script as named, line 0).</summary>
	public void EnterScriptFile(string name) { _frames.Add(new Frame("main", name, 0)); _env.CallStackStale = true; }

	// The arrays are written when next read (ShellEnvironment.CallStackStale), not on every call.
	private void PushFrame(Frame f, bool function)
		{
		_frames.Insert(0, f);
		if (function) _functionDepth++;
		_env.CallStackStale = true;
		}

	private void PopFrame(bool function)
		{
		_frames.RemoveAt(0);
		if (function) _functionDepth--;
		_env.CallStackStale = true;
		}

	private void PublishFrames()
		{
		var files = new List<string>(_frames.Count);
		var lines = new List<string>(_frames.Count);
		foreach (var f in _frames) { files.Add(f.File); lines.Add(f.CallLine.ToString()); }
		if (!_env.IsReadonly("BASH_SOURCE")) _env.SetArrayFromList("BASH_SOURCE", files);
		if (!_env.IsReadonly("BASH_LINENO")) _env.SetArrayFromList("BASH_LINENO", lines);
		if (_env.IsReadonly("FUNCNAME")) return;
		if (_functionDepth == 0) { _env.Unset("FUNCNAME"); return; }
		var names = new List<string>(_frames.Count);
		foreach (var f in _frames) names.Add(f.Func);
		_env.SetArrayFromList("FUNCNAME", names);
		}

	// Redirects made permanent by `exec >file` (kept alive on purpose)
	private readonly List<RedirectScope> _permanentScopes = [];

	// File descriptors 3+ opened by `exec 3>file` / `cmd 3<file` for in-process commands
	private readonly Dictionary<int, System.IO.Stream> _fds = [];
	public System.IO.Stream? GetFd(int fd) => _fds.TryGetValue(fd, out var s) ? s : null;

	/// <summary>Descriptor <paramref name="fd"/> for a use other than `read -u` (/dev/fd/N): a file at the offset `read -u`
	/// used (<see cref="LfReader.Release"/>).</summary>
	private System.IO.Stream? FdForOtherUse(int fd)
		{
		var s = GetFd(fd);
		if (s is not null) LfReader.Release(s);
		return s;
		}

	// errexit is suppressed inside && / || lists, if/while conditions, and negations
	private int _errexitSuppress;

	// The background job a thread belongs to (so ExecExternal can record the child pid)
	[ThreadStatic] private static BackgroundJob? _currentJob;
	internal static BackgroundJob? CurrentJob => _currentJob;

	/// <summary>Command history, set by the REPL; used by the `history` builtin. Null in script mode.</summary>
	public Bash.IO.History? History { get; set; }

	// SIGINT (Ctrl+C) handling. The REPL's CancelKeyPress handler (or `timeout`) sets the flag from
	// another thread; loop/command boundaries check it and throw InterruptException. A builtin that
	// blocks (`sleep`, `tail -f`) WAITS on InterruptHandles instead of polling the flag (the
	// architect, 2026-10-04: never Thread.Sleep for synchronization).
	private volatile bool _interrupted;
	private readonly ManualResetEventSlim _interruptEvent = new(false);
	public void RequestInterrupt() { _interrupted = true;  _interruptEvent.Set(); BlockedIo.Wake(); }
	public void ClearInterrupt()   { _interrupted = false; _interruptEvent.Reset(); }
	public bool Interrupted => _interrupted || (_parent?.Interrupted ?? false);

	/// <summary>Signalled when this shell, or the shell whose pipeline it is a stage of, is
	/// interrupted. Wait on these, then call <see cref="CheckInterrupt"/>.</summary>
	internal WaitHandle[] InterruptHandles()
		{
		var list = new List<WaitHandle>(2);
		for (var e = this; e is not null; e = e._parent) list.Add(e._interruptEvent.WaitHandle);
		return [.. list];
		}

	// The shell whose pipeline this interpreter is a stage of (null for the shell itself)
	private readonly Evaluator? _parent;

	/// <summary>If a SIGINT is pending: run the INT trap if one is set (or ignore it
	/// when the trap is empty), otherwise throw InterruptException. Clears the flag.</summary>
	public void CheckInterrupt()
		{
		if (!_interrupted)
			{
			// a pipeline stage's own interpreter: an interrupt of the shell running the pipeline
			// (Ctrl+C, `timeout`) ends the stage, as SIGINT ends every process of the pipeline
			if (_parent is { Interrupted: true }) throw new InterruptException();
			return;
			}
		ClearInterrupt();
		if (_traps.TryGetValue("INT", out var cmd))
			{
			if (cmd.Length > 0) RunTrap(cmd);   // empty => ignore the signal
			return;
			}
		throw new InterruptException();
		}

	// ── traps ───────────────────────────────────────────────────────────────────
	// Only EXIT and INT actually fire (Windows lacks the rest); other sigspecs are
	// stored but never triggered. Empty command string = ignore the signal.
	private readonly Dictionary<string, string> _traps = new(StringComparer.Ordinal);
	private bool _inTrap;       // guard against trap handlers re-triggering traps
	private bool _exitTrapRan;

	public void SetTrap(string sig, string command)
		{
		SaveTrapsForSubshell(sig);
		_traps[sig] = command;
		if (sig == "RETURN") _returnTrapCall = _callId;   // a function that sets it has it fire at its own return
		if (sig == "ERR") _errDormant = false;            // one set here runs, in any subshell
		}

	// ── DEBUG and RETURN traps, $BASH_COMMAND (DECISIONS 2026-10-11; all three were silent before) ──
	// bash 5.1, measured: DEBUG runs before each simple command, `[[ ]]`, `(( ))`, each `for` turn, an
	// arithmetic `for`'s parts, a `case` and each pipeline element (in the parent, before the stage);
	// not inside functions, `( )`, `$( )`, `<( )` or pipeline stages unless -T (functrace), with which
	// it also runs once at a function's entry. RETURN runs after `source` and after a function that set
	// it, or after every function with -T. A trap never traces itself, and `$?` survives it.

	private Node? _commandNode;     // `$BASH_COMMAND`: the command running or about to run ...
	private string? _commandText;   // ... or a head bash renders itself (`for i in a b`, `((i<2))`)
	private int _debugOff;          // > 0 inside a function, `( )`, `$( )` or a stage that does not inherit DEBUG
	private Node? _debugSkip;       // a pipeline stage's own command, already traced by the parent shell
	private bool _errDormant;       // a subshell, stage or job started without -E: the ERR trap it was handed is listed by
	                                // `trap -p` but does not run, as bash's; `trap ... ERR` set in it runs
	private Node? _errSkip;         // a stage's own simple command: the parent's ERR covers the pipeline's status (bash's: a
	                                // stage of `[[ ]]` or `(( ))` alone fires its own too, under -E)
	private int _callSeq, _callId;  // the function call running (0: none), for RETURN
	private int _returnTrapCall = -1;

	private void SetCommand(Node node) { if (!_inTrap) { _commandNode = node; _commandText = null; } }
	private void SetCommand(string text) { if (!_inTrap) { _commandText = text; _commandNode = null; } }
	private string CommandText() => _commandText ?? (_commandNode is { } n ? Bash.Parser.CommandText.Render(n.Span) : "");

	/// <summary>The DEBUG trap, if set and in force here, before the current command.</summary>
	private void DebugTrap(Node? node)
		{
		if (_inTrap || _debugOff > 0 || (node is not null && ReferenceEquals(node, _debugSkip))) return;
		if (!_traps.TryGetValue("DEBUG", out var cmd) || cmd.Length == 0) return;
		int status = _env.LastExitCode;
		RunTrap(cmd, _env.CurrentLine);
		_env.LastExitCode = status;   // the command still sees the `$?` before it
		}

	/// <summary>The RETURN trap after a function or `source` that ended with <paramref name="status"/>,
	/// read as at <paramref name="line"/>; that status is kept, whatever the trap does.</summary>
	private int ReturnTrap(int status, int line)
		{
		if (_inTrap || !_traps.TryGetValue("RETURN", out var cmd) || cmd.Length == 0) return status;
		_env.LastExitCode = status;
		RunTrap(cmd, line);
		_env.LastExitCode = status;
		return status;
		}

	/// <summary>Functions with the trace attribute (`declare -ft`): they inherit DEBUG and RETURN as with -T.</summary>
	private readonly HashSet<string> _tracedFunctions = new(StringComparer.Ordinal);

	/// <summary>`declare -ft NAME` / `+t`; false when there is no such function.</summary>
	internal bool SetFunctionTrace(string name, bool on)
		{
		if (!_functions.ContainsKey(name)) return false;
		if (on) _tracedFunctions.Add(name); else _tracedFunctions.Remove(name);
		return true;
		}

	/// <summary>Entering `$( )`, `<( )` (WordExpander): DEBUG stays outside unless -T.</summary>
	internal bool SuspendDebug() { if (Options.FuncTrace) return false; _debugOff++; return true; }
	internal void ResumeDebug(bool suspended) { if (suspended) _debugOff--; }
	public void RemoveTrap(string sig) { SaveTrapsForSubshell(sig); _traps.Remove(sig); }
	public IReadOnlyDictionary<string, string> Traps => _traps;

	/// <param name="atLine">When &gt; 0, the trap's text is read as at that line, as bash's `$LINENO`
	/// shows in it: the command's line for DEBUG and ERR (an ERR trap said line 1 until 2026-10-11), a
	/// function's definition line or the `source` line for RETURN. EXIT stays at 1, as in bash.</param>
	private void RunTrap(string command, int atLine = 0)
		{
		if (_inTrap) return;
		_inTrap = true;
		int savedBase = _lineBase, savedLine = _env.CurrentLine;
		if (atLine > 0) _lineBase = atLine - 1;
		try { RunString(command, reportErrors: true); }
		finally
			{
			_inTrap = false;
			if (atLine > 0) { _lineBase = savedBase; _env.CurrentLine = savedLine; }
			}
		}

	/// <summary>Run the EXIT trap exactly once (called at every shell-exit path).</summary>
	public void RunExitTrap()
		{
		if (_exitTrapRan) return;
		_exitTrapRan = true;
		SettleBackgroundJobs();   // every exit path passes here
		if (_traps.TryGetValue("EXIT", out var cmd) && cmd.Length > 0)
			RunTrap(cmd);
		}

	public Evaluator(ShellEnvironment? env = null)
		{
		_env      = env ?? new ShellEnvironment();
		_builtins = new Builtins(_env, this);
		_expander = new WordExpander(_env, this);
		_env.FlagsProvider = () => Options.FlagString();
		_env.CommandTextProvider = CommandText;
		_env.SubshellLevelProvider = () => _subshellBase + _subshellDepth;
		_env.PathChanged = HashClear;
		_env.ArithEval     = e => _expander.EvalArithmetic(e);
		_env.RefreshCallStack = PublishFrames;
		_env.ErrorPrefixProvider = () => ErrorPrefix;
		_env.FdStream = n => n switch { 1 => ConsoleMux.Raw ?? Console.OpenStandardOutput(), 2 => Console.OpenStandardError(), _ => FdForOtherUse(n) };
		}

	/// <summary>
	/// A pipeline stage's own interpreter. Bash runs every stage of a pipeline in a subshell, so
	/// nothing a stage sets -- variables, positionals, functions, options, traps, aliases --
	/// reaches the parent or a sibling stage. Stages used to share this shell's state on their
	/// threads: `echo x | read v` left v=x, and a `$( )` in one stage restored its snapshot over
	/// another stage's `$1` (lost parameters, lost output; DECISIONS 2026-10-03). ~2.5 µs a stage.
	/// Each has its own cwd (DECISIONS 2026-10-03). Jobs, getopts position and `exec` redirects
	/// start fresh, as in a bash subshell.
	/// Also a background job's own shell (`cmd &amp;`, DECISIONS 2026-10-05): then
	/// <paramref name="sharesInterrupts"/> is false, because an asynchronous job ignores the
	/// terminal's Ctrl+C in bash, while a pipeline stage ends with its shell.
	/// </summary>
	private Evaluator(Evaluator parent, bool sharesInterrupts = true)
		{
		_parent   = sharesInterrupts ? parent : null;
		_env      = parent._env.CloneForSubshell();
		Options   = parent.Options.Clone();
		XtraceDepth = parent.XtraceDepth;   // a stage of `$( a | b )` traces at the substitution's level
		_builtins = new Builtins(_env, this);
		_expander = new WordExpander(_env, this);
		_env.FlagsProvider = () => Options.FlagString();
		_env.CommandTextProvider = CommandText;
		_env.SubshellLevelProvider = () => _subshellBase + _subshellDepth;
		_env.PathChanged = HashClear;
		_env.ArithEval     = e => _expander.EvalArithmetic(e);
		_env.RefreshCallStack = PublishFrames;
		_env.ErrorPrefixProvider = () => ErrorPrefix;
		_env.FdStream = n => n switch { 1 => ConsoleMux.Raw ?? Console.OpenStandardOutput(), 2 => Console.OpenStandardError(), _ => FdForOtherUse(n) };
		// a subshell (a pipeline stage, a background job) inherits DEBUG and RETURN only with -T
		_debugOff = parent._debugOff + (parent.Options.FuncTrace ? 0 : 1);
		// and ERR only with -E (errtrace), as bash's subshells: a stage that inherited it fired it for its own `false`
		// once stages kept errexit (bugs list 42)
		_errDormant = parent._errDormant || !parent.Options.ErrTrace;
		_subshellBase = parent._subshellBase + parent._subshellDepth;
		_callSeq = parent._callSeq; _callId = parent._callId; _returnTrapCall = parent._returnTrapCall;
		_commandNode = parent._commandNode; _commandText = parent._commandText;
		_builtins.InheritFrom(parent._builtins);
		foreach (var kv in parent._functions) _functions[kv.Key] = kv.Value;
		_exportedFunctions.UnionWith(parent._exportedFunctions);
		foreach (var kv in parent.Aliases)    Aliases[kv.Key]    = kv.Value;
		foreach (var kv in parent._traps)     _traps[kv.Key]     = kv.Value;
		_tracedFunctions.UnionWith(parent._tracedFunctions);
		foreach (var kv in parent._fds)       _fds[kv.Key]       = kv.Value;
		foreach (var kv in parent._pathHash)  _pathHash[kv.Key]  = kv.Value;
		foreach (var kv in parent._pathHits)  _pathHits[kv.Key]  = kv.Value;
		_pinned.UnionWith(parent._pinned);
		// and the PATH it belongs to: without it the copy's first lookup cleared the table, so a `hash -p` name in a
		// pipeline stage ran the PATH's program (Windows' sort.exe for a pinned `sort`, 2026-10-30); bash's subshell
		// keeps the parent's table
		_pathHashFor = parent._pathHashFor;
		_frames.AddRange(parent._frames);
		_functionDepth = parent._functionDepth;
		_lineBase = parent._lineBase;
		_parentJobs = parent._jobs.Count > 0 ? [.. parent._jobs] : parent._parentJobs;
		TopLevelSource = parent.TopLevelSource;
		_errexitSuppress = parent._errexitSuppress;
		History = parent.History;
		}

	// ── public entry point ────────────────────────────────────────────────────

	/// <summary>Execute a node and return its exit code.</summary>
	public int Execute(Node node)
		{
		// `<( )` temp files created while expanding this node's words/redirects live
		// until the node has finished (DECISIONS 2026-09-04 #6)
		int mark = WordExpander.ProcSubMark();
		try { return ExecuteCore(node); }
		finally { WordExpander.ReleaseProcSubs(mark); }
		}

	private bool _inErrTrap;

	private int ExecuteCore(Node node)
		{
		if (Options.NoExec) return 0;
		if (node.Line > 0) _env.CurrentLine = node.Line + _lineBase;
		if (node is SimpleCommand or ConditionalExpression or ArithmeticCommand)
			{
			SetCommand(node);                       // $BASH_COMMAND
			if (_traps.Count != 0) DebugTrap(node);   // no trap set: one count test per command
			}

		int code;
		bool ownRedirectFailed = false;
		try
			{
			code = node switch
				{
				Script s                  => ExecScript(s),
				List l                    => ExecList(l),
				Pipeline p                => ExecPipeline(p),
				SimpleCommand cmd         => ExecSimpleCommand(cmd),
				ArrayElementAssign ae     => ExecArrayElementAssign(ae),
				ArrayCompoundAssign ac    => ExecArrayCompoundAssign(ac),
				ArithmeticCommand am      => ExecArithmeticCommand(am),
				BraceGroup bg             => ExecWithRedirects(bg.Body, bg.Redirects),
				Subshell ss               => ExecSubshell(ss),
				IfCommand ic              => ExecIf(ic),
				WhileCommand wc           => ExecWhile(wc),
				ForCommand fc             => ExecFor(fc),
				ArithForCommand af        => ExecArithFor(af),
				CaseCommand cc            => ExecCase(cc),
				FunctionDef fd            => ExecFunctionDef(fd),
				ConditionalExpression ce  => ExecConditional(ce),
				SelectCommand             => NotAvailableHere("select", "select (menus)"),
				CoprocCommand             => NotAvailableHere("coproc", "coproc (coprocesses)"),
				_ => throw new EvalException($"Unhandled node type: {node.GetType().Name}")
				};
			}
		catch (RedirectException ex)
			{
			// this node's own redirect failed: it fails with status 1, as in bash, and whatever
			// encloses it carries on (it used to abandon the whole statement)
			if (!ex.Reported) Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}");
			code = 1;
			ownRedirectFailed = true;
			}

		_env.LastExitCode = code;
		// a one-command pipeline sets PIPESTATUS, as bash: a simple command (an assignment, a function call), (( )),
		// [[ ]], a subshell. A compound command (if, for, { }) leaves what its last pipeline set. Only multi-command
		// and `!` pipelines set it until 2026-11-12, so `true | false; false; echo ${PIPESTATUS[*]}` gave 0 1 (facts-8a)
		if (node is SimpleCommand or ArithmeticCommand or ConditionalExpression or Subshell or ArrayElementAssign or ArrayCompoundAssign)
			_env.SetPipeStatus(code);

		// trap ERR: after a failing command/pipeline, under the same exemptions as errexit
		// (not inside && / || / ! / if-while conditions), never re-entrantly
		if (code != 0 && _errexitSuppress == 0 && !_inErrTrap
		    && node is SimpleCommand or Pipeline or ConditionalExpression or ArithmeticCommand or Subshell   // a failing `( )` here too, as bash's
		    && node is not Pipeline { Negated: true }          // `! cmd` is exempt, as for errexit
		    && (_functionDepth == 0 || Options.ErrTrace)   // not inherited by functions unless -E
		    && !_errDormant && !ReferenceEquals(node, _errSkip)   // nor by a subshell, stage or job; a stage's own command is the parent's
		    && _traps.TryGetValue("ERR", out var errCmd) && errCmd.Length > 0)
			{
			_inErrTrap = true;
			try { RunTrap(errCmd, _env.CurrentLine); }   // $LINENO: the failed command's line
			finally { _inErrTrap = false; _env.LastExitCode = code; }
			}

		// errexit: after a failing simple command, pipeline, subshell, [[ ]] or (( )), or a command whose own redirection
		// failed; never after `!`, nor after a compound command's status, which only a failure errexit ignored inside it can
		// leave (bash's: `{ false && true; }`, `if true; then ! true; fi` go on). Every `!`, brace group and case, and a
		// list ending in an ignored failure, ended the script (bugs list 43).
		if (Options.ExitOnError && code != 0 && _errexitSuppress == 0
		    && (ownRedirectFailed || node is not (IfCommand or WhileCommand or ForCommand or ArithForCommand or CaseCommand
		                                          or BraceGroup or Script or List or Pipeline { Negated: true })))
			throw new ExitException(code);

		return code;
		}

	/// <summary>Lex, parse, and execute a source string. Re-throws ExitException so
	/// callers can honor `exit`; a syntax error is reported as
	/// `bash: origin: line N: message` and yields exit code 2 (bash's convention); a
	/// runtime error yields 1.</summary>
	/// <param name="mainLoop">The shell's own input (a script, `-c`, stdin), where `set -t` (onecmd)
	/// ends the shell after one command; not `source`, `eval` or a trap, as in bash's reader loop.</param>
	public int RunString(string source, bool reportErrors = true, string origin = "bash", int syntaxErrorCode = 2, bool mainLoop = false)
		{
		var callerEnv = ShellEnvironment.Active;   // this thread runs THIS shell's code (its cwd) from here
		ShellEnvironment.Active = _env;
		try
			{
			// One top-level command at a time, as bash reads a script (DECISIONS 2026-10-11): parse a
			// command, run it, parse the next. The commands before a syntax error run, and nothing after
			// an `exit` is parsed (an installer's payload). Until then the whole text was parsed first
			// and a syntax error anywhere ran nothing.
			// tokens are lexed as the parser asks for them (phase 2), so text after an `exit` is never read
			var lexer  = new Lexer.Lexer(source);
			var parser = new Parser.Parser(lexer, source);
			bool warned = false;
			int code = 0;
			while (true)
				{
				var node = parser.ParseNext();
				// bash's one warning while reading (a here-document closed by the end of the text) comes
				// when it reads that last command, before running it
				if (!warned && parser.AtEnd)
					{
					warned = true;
					if (reportErrors)
						foreach (var (line, text) in lexer.Warnings) Console.Error.WriteLine($"{SyntaxPrefix(origin, line + _lineBase)}{text}");
					}
				if (node is null) break;
				CheckInterrupt();
				try { code = RunStatement(node); }
				catch (CommandAbortException) { code = 1; _env.LastExitCode = 1; }   // a bad `$( )` abandons this command only
				// -t / onecmd: one command (a line), then the shell ends with its status, as bash; it was
				// accepted and ignored until 2026-10-11. `set -t` itself is that one command.
				if (mainLoop && Options.OneCmd) break;
				}
			_env.LastExitCode = code;
			return code;
			}
		catch (ExitException) { throw; }
		catch (Exception ex) when (ex is Lexer.LexException or Parser.ParseException)
			{
			// bash's wording and lines (Parser.SyntaxMessage), each line with the prefix
			if (reportErrors)
				{
				foreach (var (line, text) in Parser.SyntaxMessage.For(ex, source))
					Console.Error.WriteLine($"{SyntaxPrefix(origin, line + _lineBase)}{text}");
				if (ex is Parser.ParseException { Unsupported: true } px) LogUnsupportedSyntax(px);
				}
			int status = ex is Parser.ParseException { Status: int s } ? s : syntaxErrorCode;
			_env.LastExitCode = status; return status;
			}
		catch (FatalShellException ex)  { if (reportErrors) Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); _env.LastExitCode = ex.Code; return ex.Code; }
		catch (EvalException ex)        { if (reportErrors) Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); _env.LastExitCode = 1; return 1; }
		// Last-resort guard (2026-09-11): a filesystem/permission failure anywhere in the evaluator
		// is reported as a shell error, never an unhandled exception that kills the process and
		// loses the script's prior output. BrokenPipeException is excluded — it derives from
		// IOException and carries the SIGPIPE semantics the pipeline model needs.
		catch (Exception ex) when (ex is not BrokenPipeException
		                            && ex is IOException or UnauthorizedAccessException
		                                or NotSupportedException or System.Security.SecurityException)
			{ if (reportErrors) Console.Error.WriteLine($"{ErrorPrefix}{ex.Message}"); _env.LastExitCode = 1; return 1; }
		finally { ShellEnvironment.Active = callerEnv; }
		}

	/// <summary>bash's lines for a substitution body that did not parse (item 6, phase 3), prefixed
	/// `name: command substitution: line N:`: a `$( )` body's first line is the running command's line
	/// + 1, a backquote body's the command's own (measured, bash 5.1).</summary>
	internal void ReportSubstitutionError(SubstitutionSyntaxError se)
		{
		int first = _env.CurrentLine + (se.Backquoted ? 0 : 1);
		foreach (var (k, text) in Parser.SyntaxMessage.For(se.Error, se.Shown))
			Console.Error.WriteLine($"{SyntaxPrefix("command substitution", first + k - 1)}{text}");
		if (se.Error is Parser.ParseException { Unsupported: true } px) LogUnsupportedSyntax(px);
		}

	/// <summary>A construct C#Bash refuses when it parses (`>( )`): a request it did not service (<see cref="Unserviced"/>).</summary>
	private static void LogUnsupportedSyntax(Parser.ParseException px) =>
		Unserviced.Log("bash", px.Reason.Split(':')[0], px.Reason, null, "refused when parsed, exit 2");

	/// <summary>Source a file (startup files, BASH_ENV, `source`/`.`). When silentIfMissing
	/// is set, a non-existent file is a no-op returning 0. A syntax error inside the file
	/// is contained: it fails the `source` command (status 2) and the caller continues.</summary>
	public int SourceFile(string path, bool silentIfMissing = false, IEnumerable<string>? positionals = null)
		{
		var translated = csPath.Of(path).ForFiles;
		// a device, read as bash reads a file: /dev/null is empty, /dev/stdin this command's stdin (`source /dev/stdin
		// <<< 'x=1'`, `... | source /dev/stdin`), /dev/fd/N a descriptor, left open. They were "No such file or
		// directory", 1 (red team, 2026-10-19). /dev/zero and /dev/random would never end: still refused.
		string? deviceText = null;
		if (ShellFile.Device(path) is { } dev && (dev == "null" || dev.StartsWith("fd:", StringComparison.Ordinal)))
			{
			try
				{
				if (dev == "fd:0") deviceText = Console.In.ReadToEnd();
				else using (var r = new StreamReader(ShellFile.OpenInput(path), ShellEncoding.Utf8, false, 4096, leaveOpen: true)) deviceText = r.ReadToEnd();
				}
			catch (IOException ex) { Console.Error.WriteLine($"{ErrorPrefix}{path}: {ex.Message}"); return 1; }
			}
		else if (!File.Exists(translated))
			{
			if (silentIfMissing) return 0;
			Console.Error.WriteLine($"{ErrorPrefix}{path}: No such file or directory");
			return 1;
			}
		PushFrame(new Frame("source", path, _env.CurrentLine), function: false);
		List<string>? savedPos = null;
		if (positionals is not null) { savedPos = _env.GetPositionals(); _env.SetPositionals(positionals); }
		int savedLine = _env.CurrentLine, savedBase = _lineBase;
		_lineBase = 0;   // a file numbers its own lines
		int rc;
		try
			{
			try { rc = RunString(deviceText ?? ShellEncoding.ReadAllText(translated), origin: path); }
			catch (ReturnException r) { rc = r.Code; }      // `return` at file level ends the source
			// a locked/blocked/vanished source file is an error, not a dead shell (2026-09-12)
			catch (Exception ex) when (ex is IOException and not BrokenPipeException
			                            or UnauthorizedAccessException or NotSupportedException
			                            or System.Security.SecurityException)
				{ Console.Error.WriteLine($"{ErrorPrefix}{path}: {ex.Message}"); return 1; }
			}
		finally
			{
			_env.CurrentLine = savedLine;
			_lineBase = savedBase;
			if (savedPos is not null) _env.SetPositionals(savedPos);
			PopFrame(function: false);
			}
		// RETURN after the file, out of its frame (bash: `${FUNCNAME[0]}` is the caller's), where the
		// trap is in force: the top level, -T, or a function that set it
		if (_traps.Count != 0 && (_debugOff == 0 || _returnTrapCall == _callId)) rc = ReturnTrap(rc, _env.CurrentLine);   // the `source` line
		return rc;
		}

	// ── script / list ─────────────────────────────────────────────────────────

	private int ExecScript(Script s)
		{
		int code = 0;
		foreach (var n in s.Nodes)
			{
			CheckInterrupt();
			code = RunStatement(n);
			}
		return code;
		}

	/// <summary>Execute one statement, turning a runtime EvalException (bad redirect,
	/// arithmetic error, …) into a failed command ($?=2) that the surrounding list/script
	/// continues past — matching bash, where such errors don't abort the whole script.
	/// A <see cref="FatalShellException"/> (readonly assignment, ${x:?}) ends a
	/// non-interactive shell. Control-flow exceptions still propagate.</summary>
	private int RunStatement(Node n)
		{
		try { return Execute(n); }
		catch (FatalShellException ex)
			{
			Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}");
			if (!Options.Interactive)
				throw new ExitException(ex.Code) { ExpansionError = ex.ExpansionError, ErrexitInForce = Options.ExitOnError && _errexitSuppress == 0 };
			_env.LastExitCode = ex.Code; return ex.Code;
			}
		// bash: a redirection failure is status 1; 2 is reserved for syntax-level errors
		catch (RedirectException ex) { if (!ex.Reported) Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); _env.LastExitCode = 1; return 1; }
		catch (EvalException ex) { Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); _env.LastExitCode = 2; return 2; }
		}

	private int ExecList(List l)
		{
		// Each item's Op is the connector that FOLLOWS it. && / || short-circuit
		// left-associatively (a && b || c == (a && b) || c) and bind tighter than
		// ; / newline / & — so a skip due to a failed && must NOT run past the next
		// ;/newline boundary. We decide per item whether to run it based on the
		// *previous* connector and the running exit code; a skipped item leaves the
		// code unchanged so it propagates to the next connector.
		var items = l.Items;
		int code = 0;
		ListOperator? prev = null;
		for (int i = 0; i < items.Count; i++)
			{
			var (node, op) = items[i];
			// `a && b || c &` backgrounds the whole and-or list, as bash: one job runs it. Only the last
			// pipeline went to the background until 2026-10-12 (`make && run &` made in the foreground).
			if (prev is not (ListOperator.And or ListOperator.Or) && op is ListOperator.And or ListOperator.Or)
				{
				int end = i;
				while (end < items.Count - 1 && items[end].Op is ListOperator.And or ListOperator.Or) end++;
				if (items[end].Op == ListOperator.Background)
					{
					var chain = items.GetRange(i, end - i + 1);
					chain[^1] = (chain[^1].Pipeline, null);
					StartBackgroundJob(l with { Items = chain });
					code = 0;
					_env.LastExitCode = code;
					prev = ListOperator.Background;
					i = end;
					continue;
					}
				}
			bool run = prev switch
				{
				ListOperator.And => code == 0,
				ListOperator.Or  => code != 0,
				_                => true,   // Sequential / Background / start of list
				};
			if (run)
				{
				if (op == ListOperator.Background)
					{ StartBackgroundJob(node); code = 0; }
				else
					{
					// a command followed by && or || is not subject to errexit
					bool cond = op is ListOperator.And or ListOperator.Or;
					if (cond) _errexitSuppress++;
					try { code = RunStatement(node); }
					finally { if (cond) _errexitSuppress--; }
					}
				_env.LastExitCode = code;
				}
			prev = op;
			}
		// no errexit check here: each item had its own in Execute, so a failing code left now is one errexit ignored
		// (`false && true`), which bash goes on from (bugs list 43)
		return code;
		}

	// ── background jobs ─────────────────────────────────────────────────────────
	private readonly List<BackgroundJob> _jobs = [];
	/// <summary>bash's job number: one past the highest still in the table, so once `wait` has
	/// emptied it the next job is %1 again. A counter that never reset made `kill %1` after a
	/// loop of jobs "no such job".</summary>
	private int NextJobId() => _jobs.Count == 0 ? 1 : _jobs.Max(j => j.Id) + 1;

	private void StartBackgroundJob(Node node)
		{
		var job = new BackgroundJob { Id = NextJobId(), Command = DescribeNode(node), Background = true, Finished = _jobFinished,
			Stages = node is Pipeline p ? p.Commands.Select(s => DescribeNode(s.Command)).ToList() : [] };
		var stdio = ConsoleMux.Capture();   // the job writes wherever its parent was writing, a file through its own handle (below)
		// Its own copy of the shell, taken NOW, as bash forks one at `&`. Jobs ran on this shell's own
		// state: `for f in *; do gzip "$f" & done` read $f after the loop had moved on (the last file,
		// every time), and a job's `cd` or assignment changed the parent (DECISIONS 2026-10-05).
		var shell = new Evaluator(this, sharesInterrupts: false) { _subshellBase = _subshellBase + _subshellDepth + 1 };
		shell._env.Detach();   // this shell goes on and may `cd`: the job resolves its paths itself (2026-10-17)
		job.Shell = shell;
		var output = new JobOutput();
		stdio = output.Own(stdio, shell._fds);
		job.Thread = new Thread(() =>
			{
			ConsoleMux.Apply(stdio);
			ShellEnvironment.Active = shell._env;
			_currentJob = job;
			try            { job.ExitCode = shell.Execute(node); }
			catch (ExitException ex) { job.ExitCode = ex.Code; }
			catch (InterruptException) { job.ExitCode = 128 + job.KillSignal; }   // `kill -SIG %n`
			catch          { job.ExitCode = 1; }
			finally        { output.Dispose(); job.Done = true; }
			}) { IsBackground = true };
		_jobs.Add(job);
		_env.LastBackgroundPid = job.Pid;
		job.Thread.Start();
		if (Options.Interactive) Console.Error.WriteLine($"[{job.Id}] {job.Pid}");
		}

	// ── children that outlive the shell (DECISIONS 2026-10-04, option b) ──────
	// Every external child goes into the kill-on-close job (P2), so a host that kills the shell on
	// a timeout takes its foreground work with it. A background job's children (`server &`) and
	// those started under `nohup`/`setsid` are left out of it and outlive the shell, as in bash.

	[ThreadStatic] private static bool t_detach;

	private static bool ChildOutlivesShell => t_detach || _currentJob is { Background: true };

	/// <summary>`nohup cmd [args]`: run it here, its children outliving the shell. GNU's terminal
	/// rules: stdin from a terminal reads /dev/null, stdout to a terminal appends to nohup.out, stderr
	/// to a terminal follows stdout. Under Claude Code none of them is a terminal.</summary>
	public int Nohup(List<string> args)
		{
		if (args.Count > 0 && args[0] == "--") args = args[1..];
		if (args.Count == 0) { Console.Error.WriteLine("nohup: missing operand\nTry 'nohup --help' for more information."); return 125; }
		bool inTty  = !ConsoleMux.InSwapped && ConsoleMux.PipeIn is null && ConsoleMux.RawIn is null && !Console.IsInputRedirected;
		bool outTty = !ConsoleMux.OutSwapped && ConsoleMux.PipeOut is null && !Console.IsOutputRedirected;
		bool errTty = !ConsoleMux.ErrSwapped && !Console.IsErrorRedirected;
		var redirects = new List<Redirect>();
		if (inTty) redirects.Add(new Redirect(0, RedirectKind.Input, Word.Literal("/dev/null")));
		if (outTty)
			{
			Console.Error.WriteLine(inTty ? "nohup: ignoring input and appending output to 'nohup.out'" : "nohup: appending output to 'nohup.out'");
			redirects.Add(new Redirect(1, RedirectKind.Append, Word.Literal("nohup.out")));
			}
		if (errTty) redirects.Add(new Redirect(2, RedirectKind.OutputDup, Word.Literal("1")));
		using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
		return RunDetached(args[0], args[1..]);
		}

	/// <summary>`setsid [-w] [-f] cmd [args]`: its children outlive the shell. As in a bash without
	/// job control (a script, a Claude Code call) the command runs in the foreground; `-f` -- or an
	/// interactive shell -- starts it and returns at once, `-w` waits.</summary>
	public int Setsid(List<string> args)
		{
		bool fork = Options.Interactive, wait = false;
		while (args.Count > 0 && args[0].StartsWith('-') && args[0].Length > 1)
			{
			var a = args[0]; args = args[1..];
			if (a == "--") break;
			if (a is "-f" or "--fork") fork = true;
			else if (a is "-w" or "--wait") wait = true;
			else if (a is "-c" or "--ctty") { }
			else { Console.Error.WriteLine($"setsid: invalid option -- '{a.TrimStart('-')}'"); return 1; }
			}
		if (args.Count == 0) { Console.Error.WriteLine("setsid: no command specified"); return 1; }
		if (!fork || wait) return RunDetached(args[0], args[1..]);
		var job = new BackgroundJob { Id = 0, Command = string.Join(' ', args), Background = true };
		var stdio = ConsoleMux.Capture();
		var name = args[0]; var rest = args[1..];
		var shell = new Evaluator(this, sharesInterrupts: false);   // its own copy, like a `&` job
		shell._env.Detach();
		job.Shell = shell;
		job.Thread = new Thread(() =>
			{
			ConsoleMux.Apply(stdio);
			ShellEnvironment.Active = shell._env;
			try { shell.RunAsJob(job, name, rest); } catch { }
			finally { job.Done = true; }
			}) { IsBackground = true };
		job.Thread.Start();
		AwaitSpawn(job, 1000);   // the program must exist before we return: the shell may exit next
		return 0;
		}

	private int RunDetached(string name, List<string> args)
		{
		var prev = t_detach;
		t_detach = true;
		try { return RunCommand(name, args); }
		finally { t_detach = prev; }
		}

	/// <summary>`disown [-a] [-r] [-h] [jobspec…]`: remove jobs from the table. A job's external
	/// children already outlive the shell (option b), so `-h` changes nothing here.</summary>
	public int Disown(List<string> args)
		{
		bool all = false, running = false, keep = false;
		var specs = new List<string>();
		foreach (var a in args)
			{
			if (a.StartsWith('-') && a.Length > 1 && !a.StartsWith("-%", StringComparison.Ordinal))
				foreach (var c in a[1..]) { if (c == 'a') all = true; else if (c == 'r') running = true; else if (c == 'h') keep = true;
				                            else { Console.Error.WriteLine($"{ErrorPrefix}disown: -{c}: invalid option"); Builtins.PrintUsage("disown"); return 2; } }
			else specs.Add(a);
			}
		if (keep) return 0;
		if (all || running) { _jobs.RemoveAll(j => !running || !j.Done); return 0; }
		if (specs.Count == 0)
			{
			if (_jobs.Count == 0) { Console.Error.WriteLine(ErrorPrefix + "disown: current: no such job"); return 1; }
			_jobs.RemoveAt(_jobs.Count - 1);
			return 0;
			}
		int rc = 0;
		foreach (var s in specs)
			{
			var j = FindJob(s, "disown");
			if (j is null) { Console.Error.WriteLine($"{ErrorPrefix}disown: {s}: no such job"); rc = 1; }
			else _jobs.Remove(j);
			}
		return rc;
		}

	/// <summary>Wait (bounded) until <paramref name="job"/> has started its external child, ended,
	/// or parked in `sleep`.</summary>
	private static void AwaitSpawn(BackgroundJob job, int budgetMs) => job.WaitSettled(budgetMs);

	/// <summary>At shell exit: bash has FORKED `server &` before its next line, so the process
	/// exists even if the shell exits at once. Here a job is a thread, so give any job that has not
	/// yet started its program a moment to do so (bounded, 1 s in all), or it would never start.
	/// A job parked in `sleep` is not waited for: it would cost the full second at every exit
	/// (measured 1.07 s vs 0.013 s for `sleep 30 &`). A builtin-only loop still can.</summary>
	private void SettleBackgroundJobs()
		{
		var sw = Stopwatch.StartNew();
		foreach (var j in _jobs.ToList())
			AwaitSpawn(j, (int)Math.Max(0, 1000 - sw.ElapsedMilliseconds));
		}

	/// <summary>Find a job by jobspec, job number or synthetic pid (<see cref="FindJobIn"/>).</summary>
	private BackgroundJob? FindJob(string spec, string who) => FindJobIn(_jobs, spec, who);

	/// <summary>A job as bash 5.1's get_job_spec finds it: `%N` (or N, or a synthetic pid) by number; `%`,
	/// `%%`, `%+` the current job; `%-` the previous; `%name` the job one of whose commands starts with
	/// name; `%?text` one whose command contains text, case ignored. Two jobs matching is "ambiguous job
	/// spec" (said here, as <paramref name="who"/>) and no job, like no match. A match on a pipeline's later
	/// command is always ambiguous: bash's get_job_by_name meets it twice (measured, `%?cat` against
	/// `sleep 4 | cat`). `%name`, `%?text` and a bare `%` found nothing until 2026-10-12.</summary>
	private BackgroundJob? FindJobIn(List<BackgroundJob> jobs, string spec, string who)
		{
		bool percent = spec.StartsWith('%');
		if (percent) spec = spec[1..];
		if ((percent && spec.Length == 0) || spec is "%" or "+") return jobs.LastOrDefault();
		if (spec == "-") return jobs.Count >= 2 ? jobs[^2] : null;
		if (int.TryParse(spec, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n))
			{
			if (BackgroundJob.IsSyntheticPid(n)) n = BackgroundJob.JobIdFromPid(n);
			return jobs.FirstOrDefault(j => j.Id == n);
			}
		if (!percent) return null;
		bool substring = spec.StartsWith('?');
		var name = substring ? spec[1..] : spec;
		BackgroundJob? found = null;
		foreach (var j in jobs.OrderByDescending(j => j.Id))
			{
			var stages = j.Stages.Count > 0 ? j.Stages : [j.Command];
			for (int k = 0; k < stages.Count; k++)
				{
				if (!(substring ? stages[k].Contains(name, StringComparison.OrdinalIgnoreCase) : stages[k].StartsWith(name, StringComparison.Ordinal)))
					continue;
				if (found is not null || k > 0) { Console.Error.WriteLine($"{ErrorPrefix}{who}: {name}: ambiguous job spec"); return null; }
				found = j;
				break;
				}
			}
		return found;
		}

	/// <summary>`jobs -x command [args]` (bash's execute_list_with_replacements): each word starting with `%`
	/// that names a job becomes the job's process group, and the words run as one simple command with no
	/// further expansion; a word naming no job passes through unchanged. bash's process group is the job's
	/// leader under job control (`set -m`, on when interactive) and the shell's own group otherwise, which
	/// is `$$` when the shell leads its group. Windows has no process groups, so C#Bash gives the job's pid
	/// when interactive (as `jobs -p`) and `$$` in a script, as bash 5.1 does there (DECISIONS 2026-10-12).</summary>
	public int RunWithJobGroups(List<string> words)
		{
		var table = _jobs.Count == 0 && _parentJobs is not null ? _parentJobs : _jobs;
		for (int i = 0; i < words.Count; i++)
			if (words[i].StartsWith('%') && FindJobIn(table, words[i], "jobs") is { } job)
				words[i] = (Options.Interactive ? job.Pid : Environment.ProcessId).ToString();
		return words.Count == 0 ? 0 : RunCommand(words[0], words.GetRange(1, words.Count - 1));
		}

	/// <summary>`kill` on a job: kills the external child it is running, if any.</summary>
	/// <summary>The job `kill` means: a `%spec` in this shell's own table (a subshell knows none, as bash's); a
	/// synthetic pid (`$!`) in the parent's too, as a real pid is reachable from any subshell. The watchdog idiom
	/// `( sleep 10; kill $pid ) &` said "no such job" and the job ran on (installer-a4's report, 2026-10-31).</summary>
	public BackgroundJob? FindJobForKill(string spec) =>
		FindJob(spec, "kill") ?? (!spec.StartsWith('%') && _parentJobs is not null ? FindJobIn(_parentJobs, spec, "kill") : null);

	public int KillJob(BackgroundJob job, string spec, int sig, out string? error)
		{
		error = null;
		// the job's own shell first, so its loop does not go on to the next command; then the program
		// it is running, if any
		if (!job.Done) { job.KillSignal = sig; job.Shell?.RequestInterrupt(); }
		int pid = job.ChildPid;
		if (pid > 0)
			{
			try { var proc = System.Diagnostics.Process.GetProcessById(pid); Builtins.NoteSignal(pid, sig); Builtins.KillTree(proc); } catch { }   // never a console's host
			return 0;
			}
		if (job.Done || job.Shell is not null) return 0;
		error = $"{spec}: job runs in-process and has no child to signal";
		return 1;
		}

	/// <summary>`jobs`: list active background jobs, then reap completed ones.</summary>
	/// <summary>`jobs [-lnprs] [jobspec ...]` in bash's format (jobs.c, pretty_print_job): `[1]-  Running`
	/// with the state 24 wide, the command, ` &` while it runs; -l adds the pid (5 wide), -p prints the
	/// pids alone (`kill $(jobs -p)`), -r only running jobs, -s only stopped ones (none: jobs are never
	/// stopped here). A subshell, such as a pipeline stage, lists its parent's jobs, as bash does. Until
	/// 2026-10-10 every option was ignored, the format differed, and `jobs | sed` listed nothing.</summary>
	public int ListJobs(IReadOnlyList<string> args)
		{
		bool lng = false, pids = false, running = false, stopped = false;
		var specs = new List<string>();
		foreach (var a in args)
			{
			if (specs.Count == 0 && a.Length > 1 && a[0] == '-')
				{ foreach (char c in a.AsSpan(1)) { lng |= c == 'l'; pids |= c == 'p'; running |= c == 'r'; stopped |= c == 's'; } }
			else specs.Add(a);
			}
		var table = _jobs.Count == 0 && _parentJobs is not null ? _parentJobs : _jobs;
		int rc = 0;
		var shown = new List<BackgroundJob>();
		if (specs.Count == 0) shown.AddRange(table);
		else foreach (var s in specs)
			{
			if (FindJobIn(table, s, "jobs") is { } j) shown.Add(j);
			else { Console.Error.WriteLine($"{ErrorPrefix}jobs: {s}: no such job"); rc = 1; }
			}
		foreach (var j in shown)
			{
			if (stopped || (running && j.Done)) continue;
			if (pids) { Console.WriteLine(j.Pid); continue; }
			int i = table.IndexOf(j);
			string mark = i == table.Count - 1 ? "+" : i == table.Count - 2 ? "-" : " ";
			string state = !j.Done ? "Running" : j.ExitCode == 0 ? "Done" : $"Exit {j.ExitCode}";
			Console.WriteLine($"[{j.Id}]{mark} {(lng ? $"{j.Pid,5} " : " ")}{state,-24}{j.Command}{(j.Done ? "" : " &")}");
			}
		if (ReferenceEquals(table, _jobs) && !pids) DropFinishedJobs();   // a reported Done is gone (its status kept for wait)
		return rc;
		}

	// The statuses of this shell's background jobs that have ended and left the table, by `$!` (bash's bgpids): `wait $!`
	// answers with one after `jobs` or another `wait` dropped the job, and again on a second ask. Until 2026-10-31 it said
	// "no such job", 127 (GNU, measured: 3 for a job that ended earlier, 5 and 5 again after `jobs` reported it). Bounded,
	// oldest first out; a `disown`ed job is not kept (GNU forgets it).
	private readonly Dictionary<int, int> _endedStatus = [];
	private readonly Queue<int> _endedOrder = new();
	private const int EndedKept = 4096;

	private void Remember(BackgroundJob j)
		{
		j.Thread?.Join();   // its status is written
		if (!_endedStatus.ContainsKey(j.Pid)) { _endedOrder.Enqueue(j.Pid); if (_endedOrder.Count > EndedKept) _endedStatus.Remove(_endedOrder.Dequeue()); }
		_endedStatus[j.Pid] = j.ExitCode;
		}

	/// <summary>Drop the finished jobs from the table, keeping their statuses for `wait`.</summary>
	private void DropFinishedJobs()
		{
		foreach (var j in _jobs) if (j.Done) Remember(j);
		_jobs.RemoveAll(j => j.Done);
		}

	// the jobs of the shell this one is a subshell of, for `jobs` (bash lists them in a subshell)
	private List<BackgroundJob>? _parentJobs;

	/// <summary>`wait`/`fg`: join the given jobs (or all), return the last exit code.</summary>
	// set by any job this shell started when it finishes, for `wait -n` (BackgroundJob.Finished)
	private readonly ManualResetEvent _jobFinished = new(false);

	/// <summary>`wait [-fn] [-p VAR] [id ...]` (and `fg`). -n waits for the NEXT of the jobs (all of
	/// them, or the ids given) to finish and returns its status, 127 when there are none; -p VAR is
	/// set to that job's id. -n and -p were accepted and ignored until 2026-10-10, so `wait -n` did not
	/// wait at all and a pool of jobs ran unbounded.</summary>
	public int WaitJobs(IReadOnlyList<string> args, bool report = false)
		{
		bool next = false; string? pVar = null;
		var specs = new List<string>();
		for (int i = 0; i < args.Count; i++)
			{
			var a = args[i];
			if (a == "--") { specs.AddRange(args.Skip(i + 1)); break; }
			if (specs.Count == 0 && a.Length > 1 && a[0] == '-' && !int.TryParse(a, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _))
				{
				foreach (char c in a.AsSpan(1))
					if (c == 'n') next = true;
					else if (c == 'p' && i + 1 < args.Count) { pVar = args[++i]; break; }
				continue;
				}
			specs.Add(a);
			}
		if (next) return WaitNext(specs, pVar);
		int code = WaitEach(specs, report, out var last);
		if (pVar is not null && last is not null) _env.Set(pVar, last.Pid.ToString());
		return code;
		}

	private int WaitNext(List<string> specs, string? pVar)
		{
		var candidates = specs.Count == 0 ? _jobs.ToList()
		               : specs.Select(s => FindJob(s, "wait")).OfType<BackgroundJob>().ToList();
		if (candidates.Count == 0) return 127;
		var wakers = new List<WaitHandle> { _jobFinished };
		wakers.AddRange(InterruptHandles());
		while (true)
			{
			_jobFinished.Reset();   // before looking: a job finishing after the look sets it again
			if (candidates.FirstOrDefault(j => j.Done) is { } done)
				{
				Remember(done);   // joins it: its status is written
				_jobs.Remove(done);
				if (pVar is not null) _env.Set(pVar, done.Pid.ToString());
				return done.ExitCode;
				}
			WaitHandle.WaitAny(wakers.ToArray());
			CheckInterrupt();
			}
		}

	private int WaitEach(List<string> specs, bool report, out BackgroundJob? last)
		{
		last = null;
		int code = 0;
		if (specs.Count == 0)
			{
			foreach (var j in _jobs.ToList()) { if (report) Console.WriteLine(j.Command); j.Thread.Join(); last = j; }
			}
		else
			{
			foreach (var spec in specs)
				{
				if (spec.StartsWith('-') && !int.TryParse(spec, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out _)) continue;   // -f: no job control, nothing to do
				var j = FindJob(spec, "wait");
				if (j is null)
					{
					bool percent = spec.StartsWith('%');
					if (!percent && int.TryParse(spec, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var pid))
						{
						// a job of ours that has ended and left the table: its status, as bash's bgpids keeps it
						if (_endedStatus.TryGetValue(pid, out var ended)) { code = ended; continue; }
						// a real pid: wait for that process if it is still around
						if (!BackgroundJob.IsSyntheticPid(pid))
							{
							try { System.Diagnostics.Process.GetProcessById(pid).WaitForExit(); code = 0; continue; }
							catch { }
							}
						Console.Error.WriteLine($"{ErrorPrefix}wait: pid {pid} is not a child of this shell");   // GNU's words for a pid
						code = 127; continue;
						}
					Console.Error.WriteLine($"{ErrorPrefix}wait: {spec}: no such job");
					code = 127; continue;
					}
				if (report) Console.WriteLine(j.Command);
				j.Thread.Join();
				code = j.ExitCode;
				last = j;
				}
			}
		DropFinishedJobs();
		return code;
		}

	public bool HasJobs => _jobs.Count > 0;

	/// <summary>The job table `jobs` shows (a subshell sees its parent's until it starts one of its own).</summary>
	public IReadOnlyList<BackgroundJob> JobTable => _jobs.Count == 0 && _parentJobs is not null ? _parentJobs : _jobs;

	/// <summary>A job's text as `jobs` shows it: bash's command printer in its job mode
	/// (<see cref="Bash.Parser.CommandPrinter.Command"/>). Until 2026-10-12 a reconstruction that named a
	/// compound command by its node type (`BraceGroup`) and dropped assignments and redirections.</summary>
	private static string DescribeNode(Node n) => Bash.Parser.CommandPrinter.Command(n);

	/// <summary>
	/// The raw byte stream a byte-oriented builtin should write stdout to, or null when
	/// output is being text-captured (command substitution) — in which case the caller
	/// should write decoded text to Console.Out instead. Precedence: capture, then file
	/// redirect, then pipeline stage, then the real terminal.
	/// </summary>
	public static System.IO.Stream? CurrentRawStdout()
		{
		if (ConsoleMux.Capturing) return null;
		if (ConsoleMux.Raw is not null) return ConsoleMux.Raw;
		if (ConsoleMux.PipeOut is not null) return ConsoleMux.PipeOut;
		return Console.OpenStandardOutput();
		}

	/// <summary>Byte-faithful view of the current stdin for byte builtins (cat, head/tail -c, wc -c,
	/// cmp, od, tee, checksums…): the pipe or `&lt; file` behind this thread's stdin, the process's
	/// own stdin when nothing was installed, or null when stdin is text (here-doc/here-string),
	/// in which case the caller reads <c>Console.In</c>. A text read of the same stdin may have
	/// read ahead (`{ read -r x; cat; } &lt; f`), so what it buffered and did not consume comes
	/// first -- the stream used to start past it and the rest of the file was lost (2026-10-03).</summary>
	public static System.IO.Stream? CurrentRawStdin()
		{
		var raw = ConsoleMux.RawIn
		       ?? (ConsoleMux.InSlot is null && Console.IsInputRedirected ? new StdinStream() : null);
		if (raw is null) return null;
		if (ConsoleMux.In is LfReader lf && lf.TakeBuffered() is { Length: > 0 } pending)
			return new PrefixedStream(ShellEncoding.Utf8.GetBytes(pending), raw);
		return raw;
		}

	// ── pipeline ──────────────────────────────────────────────────────────────

	// CPU time of the external children this process has waited for (bash's `time` counts the
	// shell's own CPU plus its children's; Windows counts a process's own only). Ticks.
	private static long s_childUserTicks, s_childSysTicks;

	internal static void AddChildCpu(Process p)
		{
		try
			{
			System.Threading.Interlocked.Add(ref s_childUserTicks, p.UserProcessorTime.Ticks);
			System.Threading.Interlocked.Add(ref s_childSysTicks, p.PrivilegedProcessorTime.Ticks);
			}
		catch { }   // a process whose times cannot be read: counted as zero
		}

	/// <summary>The user and system CPU of every waited-for child so far, in ticks (`times`).</summary>
	internal static (long User, long Sys) ChildCpuTicks() =>
		(System.Threading.Interlocked.Read(ref s_childUserTicks), System.Threading.Interlocked.Read(ref s_childSysTicks));

	/// <summary>`time [-p] pipeline`: run it, then report real/user/sys on the shell's stderr in
	/// TIMEFORMAT (bash's default when unset; nothing when set but empty). DECISIONS 2026-10-04.</summary>
	private int ExecTimedPipeline(Pipeline p)
		{
		var self = Process.GetCurrentProcess();
		var u0 = self.UserProcessorTime.Ticks + System.Threading.Interlocked.Read(ref s_childUserTicks);
		var s0 = self.PrivilegedProcessorTime.Ticks + System.Threading.Interlocked.Read(ref s_childSysTicks);
		var sw = Stopwatch.StartNew();
		int rc = ExecPipeline(p with { Timed = false });
		double real = sw.Elapsed.TotalSeconds;
		self.Refresh();
		double user = (self.UserProcessorTime.Ticks + System.Threading.Interlocked.Read(ref s_childUserTicks) - u0) / (double)TimeSpan.TicksPerSecond;
		double sys  = (self.PrivilegedProcessorTime.Ticks + System.Threading.Interlocked.Read(ref s_childSysTicks) - s0) / (double)TimeSpan.TicksPerSecond;
		string? fmt = p.TimePosix ? "real %2R\nuser %2U\nsys %2S"
		            : _env.IsSet("TIMEFORMAT") ? _env.Get("TIMEFORMAT")
		            : "\nreal\t%3lR\nuser\t%3lU\nsys\t%3lS";
		if (fmt.Length > 0)
			{
			var err = ConsoleMux.Err;
			string report;
			try { report = FormatTime(fmt, real, user, sys) + "\n"; }
			catch (TimeFormatException ex) { report = $"{ErrorPrefix}TIMEFORMAT: `{ex.Char}': invalid format character\n"; }
			lock (err) { err.Write(report); err.Flush(); }
			}
		return rc;
		}

	private sealed class TimeFormatException(char c) : Exception { public char Char { get; } = c; }

	/// <summary>bash's TIMEFORMAT: `%%`, and `%[p][l]R|U|S` (p = 0-3 decimals, default 3; l = MmSS.FFFs),
	/// `%P` = CPU percentage (user+sys)/real. Fractions are truncated, as bash does.</summary>
	private static string FormatTime(string fmt, double real, double user, double sys)
		{
		var sb = new System.Text.StringBuilder();
		for (int i = 0; i < fmt.Length; i++)
			{
			char c = fmt[i];
			if (c != '%' || i + 1 >= fmt.Length) { sb.Append(c); continue; }
			int j = i + 1;
			if (fmt[j] == '%') { sb.Append('%'); i = j; continue; }
			int prec = 3; bool lng = false;
			if (char.IsAsciiDigit(fmt[j])) { prec = Math.Min(3, fmt[j] - '0'); j++; }
			if (j < fmt.Length && fmt[j] == 'l') { lng = true; j++; }
			if (j >= fmt.Length) { sb.Append(fmt, i, fmt.Length - i); break; }
			double? v = fmt[j] switch { 'R' => real, 'U' => user, 'S' => sys, _ => null };
			if (fmt[j] == 'P')
				{
				sb.Append((real > 0 ? (user + sys) * 100 / real : 0).ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
				i = j;
				continue;
				}
			if (v is null) throw new TimeFormatException(fmt[j]);   // bash: an error, and no report
			sb.Append(lng ? LongSeconds(v.Value, prec) : Truncated(v.Value, prec));
			i = j;
			}
		return sb.ToString();
		}

	private static string Truncated(double seconds, int prec)
		{
		double scale = Math.Pow(10, prec);
		double t = Math.Floor(Math.Max(0, seconds) * scale) / scale;
		return t.ToString("F" + prec, System.Globalization.CultureInfo.InvariantCulture);
		}

	private static string LongSeconds(double seconds, int prec)
		{
		seconds = Math.Max(0, seconds);
		long minutes = (long)(seconds / 60);
		return $"{minutes}m{Truncated(seconds - minutes * 60, prec)}s";
		}

	private int ExecPipeline(Pipeline p)
		{
		if (p.Timed) return ExecTimedPipeline(p);
		if (p.Commands.Count == 1)
			{
			int c;
			if (p.Negated) { _errexitSuppress++; try { c = Execute(p.Commands[0].Command); } finally { _errexitSuppress--; } }
			else c = Execute(p.Commands[0].Command);
			_env.SetPipeStatus(c);
			return p.Negated ? (c == 0 ? 1 : 0) : c;
			}
		// each stage's shell copies this shell's errexit level, as bash's stages (subshells) keep -e as the pipeline's place
		// has it: a failing command stops its stage. Only `!` ignores it throughout. It was raised for every pipeline, so
		// no stage ever stopped (bugs list 42).
		if (!p.Negated) return ExecPipelineThreaded(p);
		_errexitSuppress++;
		try { return ExecPipelineThreaded(p); }
		finally { _errexitSuppress--; }
		}

	/// <summary>
	/// Every stage but the last runs on its own thread, the last on this (the caller's) thread — builtins, compound commands and externals
	/// alike — joined by <see cref="PipeBuffer"/>s. A stage's Console.In/Out are its pipe
	/// ends (per-thread, via <see cref="ConsoleMux"/>); the last stage inherits the caller's
	/// stdout (so `x=$(a | b)` captures and `{ a | b; } >f` writes the file). When a stage
	/// finishes it closes its read end, so an upstream producer's next write raises
	/// <see cref="BrokenPipeException"/> (status 141) — bash's SIGPIPE — which also ends an
	/// external producer (ExecExternal kills it). Each stage runs on its OWN interpreter, a
	/// copy of this shell's state, as bash runs each stage in a subshell (DECISIONS 2026-10-03).
	/// </summary>
	private int ExecPipelineThreaded(Pipeline p)
		{
		var stages = p.Commands;
		int n = stages.Count;
		var pipes = new PipeBuffer[n - 1];
		for (int i = 0; i < n - 1; i++) pipes[i] = new PipeBuffer();
		// `shopt -s lastpipe` with job control off (a script; this shell's monitor option is its interactivity): the last
		// stage runs in this shell itself, as bash's, so what it sets stays and exit, return, break and continue act here
		bool inShell = Options.LastPipe && !Options.Interactive;
		var shells = new Evaluator[n];   // built here, before any stage runs: the parent is idle
		for (int i = 0; i < n; i++)
			{
			// DEBUG for a stage's own simple command runs here, in this shell, before the stage starts
			// (bash runs it in the parent before forking); the stage's shell then skips it
			var top = stages[i].Item1;
			if (top is SimpleCommand or ConditionalExpression or ArithmeticCommand)
				{
				SetCommand(top);
				if (top.Line > 0) _env.CurrentLine = top.Line + _lineBase;
				if (_traps.Count != 0) DebugTrap(top);
				}
			shells[i] = inShell && i == n - 1 ? this
			          : new Evaluator(this) { _debugSkip = top, _errSkip = top as SimpleCommand,
			                                  _subshellBase = _subshellBase + _subshellDepth + (top is SimpleCommand or Subshell ? 0 : 1) };
			}

		var exitCodes = new int[n];
		var bodies    = new Action[n];
		var threads   = new Thread[n - 1];
		var parent    = ConsoleMux.Capture();
		var utf8      = ShellEncoding.Utf8;
		var job       = _currentJob;   // `a | b &`, `nohup f` (f runs a pipeline): every stage's children outlive the shell
		var detach    = t_detach;

		for (int i = 0; i < n; i++)
			{
			int idx = i;
			bool own = inShell && idx == n - 1;
			var (stageNode, stderrToo) = stages[idx];
			bodies[idx] = () =>
				{
				ConsoleMux.Apply(parent);
				ShellEnvironment.Active = shells[idx]._env;   // the stage's own cwd for every relative path it resolves
				_currentJob = job;
				t_detach = detach;
				TextReader? reader = null;
				System.IO.StreamWriter? writer = null;
				if (idx > 0)
					{
					// LF-only lines by block scan, one buffer for every command of this stage
					reader = new LfReader(pipes[idx - 1].ReadEnd);
					ConsoleMux.SetIn(reader);
					ConsoleMux.PipeIn = pipes[idx - 1].ReadEnd;
					ConsoleMux.RawIn = pipes[idx - 1].ReadEnd;   // byte builtins read the pipe directly
					}
				else ConsoleMux.PipeIn = null;
				if (idx < n - 1)
					{
					// buffered, written when each builtin finishes (Builtins.FlushBuffered) and when the stage ends (below),
					// as bash's builtins: it was a write a line (step (b), 2026-10-28). A closed reader is seen at the flush.
					writer = new System.IO.StreamWriter(pipes[idx].WriteEnd, utf8, 4096) { AutoFlush = false, NewLine = "\n" };
					ConsoleMux.SetOut(writer);
					ConsoleMux.Raw = pipes[idx].WriteEnd;
					ConsoleMux.Capturing = false;
					ConsoleMux.PipeOut = pipes[idx].WriteEnd;
					if (stderrToo) ConsoleMux.SetErr(writer);
					}
				else ConsoleMux.PipeOut = null;

				try { exitCodes[idx] = shells[idx].Execute(stageNode); }
				catch (Exception) when (own)  { throw; }   // in this shell itself: whatever ends it acts here, as a plain command's
				catch (ExitException ex)      { exitCodes[idx] = ex.Code; }
				catch (CommandAbortException) { exitCodes[idx] = 1; }   // a bad `$( )` ends this stage only (phase 3)
				catch (BrokenPipeException)   { exitCodes[idx] = 141; }
				catch (InterruptException)    { exitCodes[idx] = 130; }
				catch (FatalShellException ex){ Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); exitCodes[idx] = ex.Code; }
				catch (EvalException ex)      { Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); exitCodes[idx] = 2; }
				catch (IOException)           { exitCodes[idx] = 141; }
				catch (Exception)             { exitCodes[idx] = 1; }
				finally
					{
					try { ConsoleMux.Out.Flush(); } catch { }
					if (idx < n - 1) pipes[idx].CloseWrite();          // EOF downstream
					if (idx > 0)     pipes[idx - 1].CloseRead();       // SIGPIPE upstream
					}
				};
			}

		// Every stage but the last on a thread of its own; the last on this thread, idle until the stages end anyway: a
		// thread's start is most of a pipeline of builtins (~50 us a stage since .NET 10, measured 2026-12-04), so this
		// is one fewer per pipeline (half of `a | b`'s). The last stage runs in its own shell (shells[n - 1]), or with
		// lastpipe in this one; this thread's console state and active shell are put back after it (Capture/Apply hold
		// every pipe-related field).
		for (int k = 0; k < n - 1; k++)
			{
			threads[k] = new Thread(new ThreadStart(bodies[k])) { IsBackground = true, Name = $"pipe-stage-{k}" };
			threads[k].Start();
			}
		var active = ShellEnvironment.Active;
		var debugSkip = _debugSkip;
		// its DEBUG trap ran above, as every stage's; its ERR trap runs here too, as bash's (`true | false` runs it twice)
		if (inShell) _debugSkip = stages[n - 1].Item1;
		// an exit, return, break or continue (or an error) in the stage run here leaves without waiting for the others,
		// as bash's: they end on the read end closed under them, or on their own
		try { bodies[n - 1](); }
		finally { ConsoleMux.Apply(parent); ShellEnvironment.Active = active; _debugSkip = debugSkip; }
		foreach (var t in threads) t.Join();

		_env.SetPipeStatusList(exitCodes.Select(c => c.ToString()).ToList());
		int worstCode = exitCodes.Max();
		int lastCode  = exitCodes[n - 1];
		int result    = Options.PipeFail ? worstCode : lastCode;
		return p.Negated ? (result == 0 ? 1 : 0) : result;
		}

	private int ExecArrayElementAssign(ArrayElementAssign ae)
		{
		var idxStr = _expander.ExpandToString(ae.Index);
		var val    = _expander.ExpandToString(ae.Value);
		// the subscript as written (`a[$i]=zero`), the value expanded, as bash; the subscript showed expanded (red team F11)
		if (Options.XTrace) Xtrace($"{ae.ArrayName}[{ae.IndexText ?? idxStr}]{(ae.Append ? "+=" : "=")}{XtraceValue(val)}");

		if (_env.IsAssoc(ae.ArrayName))
			{
			if (ae.Append) _env.AppendAssocElement(ae.ArrayName, idxStr, val);
			else _env.SetAssocElement(ae.ArrayName, idxStr, val);
			}
		else
			{
			int idx = (int)_expander.EvalArithmetic(idxStr);
			if (ae.Append) _env.AppendArrayElement(ae.ArrayName, idx, val);
			else _env.SetArrayElement(ae.ArrayName, idx, val);
			}
		return 0;
		}

	private int ExecArrayCompoundAssign(ArrayCompoundAssign ac)
		{
		// set -x prints a compound assignment as written (bash: `+ a=(1 "2 3")`)
		if (Options.XTrace)
			Xtrace(ac.Span.IsKnown ? ac.Span.Text.Trim()
			       : $"{ac.ArrayName}{(ac.Append ? "+=" : "=")}({string.Join(" ", ac.Values.Select(w => w.Raw ?? XtraceWord(_expander.ExpandToString(w))))})");
		// [key]=value elements target an associative (or explicit-index) array. The key may span
		// word parts -- ["$k"]=v, [$i]=v -- so each element is split structurally, then the key
		// and the value are expanded separately (a key containing "]=" stays intact).
		if (ac.Values.Count > 0 && ac.Values.All(w => w.Parts.Count > 0 && w.Parts[0] is LiteralPart lp && lp.Value.StartsWith('[')
		                                              && w.TrySplitIndexedAssignment(1, out _, out _)))
			{
			if (!ac.Append && !_env.IsAssoc(ac.ArrayName)) _env.SetArrayFromList(ac.ArrayName, []);
			foreach (var w in ac.Values)
				{
				w.TrySplitIndexedAssignment(1, out var keyWord, out var valWord);
				var key = _expander.ExpandToString(keyWord); var val = _expander.ExpandToString(valWord);
				if (_env.IsAssoc(ac.ArrayName)) _env.SetAssocElement(ac.ArrayName, key, val);
				else _env.SetArrayElement(ac.ArrayName, (int)_expander.EvalArithmetic(key), val);
				}
			return 0;
			}
		var values = ac.Values.SelectMany(w => _expander.ExpandToFields(w)).ToList();
		if (ac.Append) _env.AppendArrayFromList(ac.ArrayName, values);
		else _env.SetArrayFromList(ac.ArrayName, values);
		return 0;
		}

	private int ExecArithmeticCommand(ArithmeticCommand am)
		{
		using var scope = am.Redirects.Count > 0 ? ApplyRedirects(am.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		// An arithmetic error is this command's own failure, as bash's: reported here, inside its redirections (so
		// `2>/dev/null` silences it), status 1, in bash's "((: EXPR : " shape. It escaped as an exception past them and
		// was reported outside with status 2 (2026-10-30). The message's words are still C#Bash's, not bash's.
		try
			{
			// set -x shows the expression after its expansions, which run once (bash: `((  x = 5 + 1  ))`, after a `$( )`'s
			// own trace); it showed the text as written, `$y` and all (red team F12, 2026-10-19)
			if (Options.XTrace)
				{
				var expanded = _expander.ExpandArithText(am.Expression);
				Xtrace($"(( {expanded} ))");
				return _expander.EvalExpandedArithmetic(expanded, command: true) != 0 ? 0 : 1;
				}
			long v = _expander.EvalArithmetic(am.Expression, command: true);
			return v != 0 ? 0 : 1;
			}
		// not a fatal one (set -u's unbound variable, ${x:?}, a readonly assigned): that ends a non-interactive shell, as
		// bash's, and goes on up as before (its message still escapes the redirection, where bash's does not: not matched)
		catch (EvalException ex) when (ex is not FatalShellException)
			{
			Console.Error.WriteLine(ex is ArithException ? $"{ex.Prefix ?? ErrorPrefix}((: {ex.Message}" : $"{ex.Prefix ?? ErrorPrefix}((: {am.Expression.Trim()} : {ex.Message}");
			return 1;
			}
		}

	// ── simple command ────────────────────────────────────────────────────────

	/// <summary>A command word that is not a plain literal, expanded like any word: its first field is
	/// the command, the rest lead <paramref name="args"/>. Out of line, so the hot path stays small.</summary>
	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
	private string ExpandCommandWord(Word name, List<string> args, out bool vanished)
		{
		var fields = _expander.ExpandToFields(name);
		vanished = fields.Count == 0;
		if (vanished) return "";
		for (int i = 1; i < fields.Count; i++) args.Add(fields[i]);
		return fields[0];
		}

	/// <summary>The command word and every argument expanded to nothing: no command runs, but its
	/// redirects are still made, as for a command with no name.</summary>
	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
	private int NoCommandLeft(SimpleCommand cmd)
		{
		if (cmd.Redirects.Count > 0) { using var _ = ApplyRedirects(cmd.Redirects); }
		return _expander.LastSubstStatus ?? 0;
		}

	/// <summary>An argument word that is an assignment under -k: an unquoted `NAME=` or `NAME+=` at its
	/// start; the value is the rest of the word.</summary>
	private static (string Name, bool Append, Word Value)? KeywordAssignment(Word w)
		{
		// a declaration builtin's `NAME=value` argument arrives parsed (AssignmentArgPart, rev 147)
		if (w.Parts is [AssignmentArgPart { Index: null } ap])
			return ap.Name.EndsWith('+') ? (ap.Name[..^1], true, ap.Value) : (ap.Name, false, ap.Value);
		if (w.Parts is not [LiteralPart first, ..]) return null;
		var m = System.Text.RegularExpressions.Regex.Match(first.Value, @"^([A-Za-z_][A-Za-z0-9_]*)(\+?)=");
		if (!m.Success) return null;
		var rest = new List<WordPart>(w.Parts.Count);
		if (m.Length < first.Value.Length) rest.Add(new LiteralPart(first.Value[m.Length..]));
		rest.AddRange(w.Parts.Skip(1));
		return (m.Groups[1].Value, m.Groups[2].Length > 0, new Word(rest));
		}

	private int ExecSimpleCommand(SimpleCommand cmd)
		{
		// Assignments: a bare assignment statement reports the status of the last
		// command substitution it ran (x=$(false) → $?=1), otherwise 0.
		var tempAssign = new List<(string, string)>();
		_expander.ResetSubstStatus();
		foreach (var (rawName, valWord) in cmd.Assignments)
			{
			bool append = rawName.EndsWith('+');
			var name = append ? rawName[..^1] : rawName;
			var val = _expander.ExpandToString(valWord);
			// set -x traces each assignment as it is made, a prefix one before its command (bash); none was traced
			if (Options.XTrace) Xtrace($"{name}{(append ? "+=" : "=")}{XtraceValue(val)}");
			if (cmd.Name is null)
				{
				if (append) _env.Append(name, val); else _env.Set(name, val);
				}
			else
				tempAssign.Add((name, append ? _env.Get(name) + val : val));
			}

		if (cmd.Name is null)
			{
			// `$(< file)` — a lone input redirect inside a substitution: the file's contents
			if (cmd.Assignments.Count == 0 && ConsoleMux.Capturing
			    && cmd.Redirects is [{ Kind: RedirectKind.Input } only])
				{
				string word;
				try { word = ExpandRedirectWord(only.Target); }
				catch (RedirectException ex) { Console.Error.WriteLine($"{ErrorPrefix}{ex.Message}"); return 1; }
				var path = csPath.Of(word).ForFiles;
				try { Console.Out.Write(ShellEncoding.ReadAllText(path)); return 0; }
				catch (Exception ex) { Console.Error.WriteLine($"{ErrorPrefix}{word}: {RedirectMessage(path, ex)}"); return 1; }   // was .NET's text
				}
			if (cmd.Redirects.Count > 0)
				{
				// redirects with no command (`> file` truncates it) — apply and release
				using var _ = ApplyRedirects(cmd.Redirects);
				}
			return _expander.LastSubstStatus ?? 0;
			}

		// The command word is expanded like any other word -- field splitting, "$@", globs, braces --
		// and its first field is the command: `f() { "$@"; }`, `c="ls -l"; $c`. It was expanded as ONE
		// string, so those ran "echo a b" as a command name (every build back to rev 80). A plain
		// literal name, nearly every command, keeps the cheap path.
		var args = new List<string>();
		bool nameVanished = false;   // `$empty` / `"$@"` with no arguments: the first argument is the command
		string namStr = cmd.Name.IsPlainLiteral   // cached on the node: loops reuse it
			? _expander.ExpandToString(cmd.Name)
			: ExpandCommandWord(cmd.Name, args, out nameVanished);

		// Alias expansion (only with `shopt -s expand_aliases`): the alias text replaces
		// the command word; its first word is the new command, the rest lead the args.
		if (Options.ExpandAliases && cmd.Name.Parts is [LiteralPart] && Aliases.TryGetValue(namStr, out var aliasText))
			{
			var seen = new HashSet<string>(StringComparer.Ordinal) { namStr };
			while (true)
				{
				var tokens = new Lexer.Lexer(aliasText).Tokenize();
				var parsed = new Parser.Parser(tokens, aliasText).Parse();
				if (parsed.Nodes is [SimpleCommand ac] && ac.Name is not null)
					{
					namStr = _expander.ExpandToString(ac.Name);
					args.AddRange(ac.Args.SelectMany(_expander.ExpandToFields));
					foreach (var (n, v) in ac.Assignments) tempAssign.Add((n, _expander.ExpandToString(v)));
					if (!seen.Add(namStr) || !Aliases.TryGetValue(namStr, out aliasText)) break;
					continue;
					}
				break;
				}
			}

		foreach (var argWord in cmd.Args)
			{
			// -k / keyword: a `NAME=value` word anywhere after the command name is an assignment for
			// this command, as a prefix one is, not an argument (bash; even `declare D=1` loses it).
			// Accepted and ignored until 2026-10-11.
			if (Options.Keyword && KeywordAssignment(argWord) is var (kwName, kwAppend, kwValue))
				{
				var kv = _expander.ExpandToString(kwValue);
				tempAssign.Add((kwName, kwAppend ? _env.Get(kwName) + kv : kv));
				continue;
				}
			// A word almost always expands to one field — Add directly rather than
			// AddRange (avoids the IEnumerable/ICollection/CopyTo path). Marginal win
			// in practice; the real per-iteration cost is allocation in ExpandToFields.
			var fields = _expander.ExpandToFields(argWord);
			if (fields.Count == 1) args.Add(fields[0]);
			else                   args.AddRange(fields);
			}
		if (nameVanished)
			{
			if (args.Count == 0) return NoCommandLeft(cmd);
			namStr = args[0];
			args.RemoveAt(0);
			}

		// -x: xtrace
		if (Options.XTrace)
			{
			Xtrace(string.Join(" ", args.Prepend(namStr).Select(a => XtraceWord(a.Replace(Bash.Lexer.Lexer.ArrayLiteralMark.ToString(), "")))));   // never show the parser's array mark
			// `export` and `readonly` trace each assignment they make too, as bash (`+ export 'e1=x y'` then
			// `+ e1='x y'`); `declare` and `local` do not (red team F11, 2026-10-19)
			if (namStr is "export" or "readonly")
				foreach (var a in args)
					if (a.IndexOf('=') is > 0 and var eq && IsAssignmentName(a[..eq].TrimEnd('+')))
						Xtrace($"{a[..eq]}={XtraceValue(a[(eq + 1)..])}");
			}

		// `exec` with only redirects makes them permanent for the rest of the shell;
		// `exec cmd` replaces the shell: run it and exit with its status.
		if (namStr == "exec")
			{
			if (args.Count == 0)
				{
				_permanentScopes.Add(ApplyRedirects(cmd.Redirects));
				return 0;
				}
			int ai = 0;
			while (ai < args.Count && args[ai].StartsWith('-') && args[ai].Length > 1)
				{
				if (args[ai] == "-a" && ai + 1 < args.Count) ai += 2;      // -a name: argv[0] override (ignored)
				else if (args[ai] is "-c" or "-l") ai++;
				else break;
				}
			var execArgs = args.Skip(ai + 1).ToList();
			int rc = ExecExternalOrBuiltin(args[ai], execArgs, tempAssign, cmd.Redirects);
			throw new ExitException(rc);
			}

		// Redirects are applied in exactly one place per command type. Builtins and
		// functions run in-process, so they take ApplyRedirects' Console swap. External
		// processes write to OS handles that a Console swap can't reach (and opening the
		// same file twice throws a sharing violation), so ExecExternal owns their fd-map.
		// Bash's lookup order: function, then builtin, then PATH. A function named after a builtin
		// utility (`rev(){ ...; }`) must shadow it, as `type` (Classify) already reports; until
		// 2026-10-04 the builtin was tried first and the function never ran.
		namStr = UnixBinName(namStr);
		_functions.TryGetValue(namStr, out var fn);
		if (fn is not null || (Builtins.Has(namStr) && !HashPinned(namStr)))   // a `hash -p` name runs its program
			{
			using var redirectScope = cmd.Redirects.Count > 0 ? ApplyRedirects(cmd.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
			using var tempScope = ApplyTempAssignments(tempAssign);
			if (fn is not null) return ExecFunction(fn, args);
			return _builtins.TryExecute(namStr, args, out int builtinCode) ? builtinCode : 127;
			}

		return ExecExternal(namStr, args, tempAssign, cmd.Redirects);
		}

	/// <summary>`VAR=x builtin` / `VAR=x func`: set for the duration, then restore.</summary>
	private IDisposable? ApplyTempAssignments(List<(string, string)> tempAssign)
		{
		if (tempAssign.Count == 0) return null;
		var saved = new List<(string name, string? old, bool wasExported, bool declaredUnset)>();
		foreach (var (n, v) in tempAssign)
			{
			saved.Add((n, _env.IsSet(n) ? _env.Get(n) : null, _env.IsExported(n), _env.IsDeclaredUnset(n)));
			_env.Set(n, v); _env.Export(n);
			}
		return new TempScope(() =>
			{
			foreach (var (n, old, exp, declaredUnset) in saved)
				{
				// a `local x` with no value goes back to that, not to an unset that also deletes an outer x
				if (declaredUnset) { _env.RestoreDeclaredUnset(n); if (!exp) _env.Unexport(n); }
				else if (old is null) _env.Unset(n);
				else { _env.Set(n, old); if (!exp) _env.Unexport(n); }
				}
			});
		}

	private sealed class TempScope(Action onDispose) : IDisposable
		{
		public void Dispose() => onDispose();
		}

	/// <summary>For `exec cmd`: an external if one resolves, else the builtin of that name.</summary>
	private int ExecExternalOrBuiltin(string name, List<string> args, List<(string, string)> tempAssign, List<Redirect> redirects)
		{
		if (ResolveOnPath(name) is null && Builtins.Has(name))
			{
			_permanentScopes.Add(ApplyRedirects(redirects));
			return _builtins.TryExecute(name, args, out int code) ? code : 127;
			}
		return ExecExternal(name, args, tempAssign, redirects);
		}

	// PATH-resolution cache for external commands — backs the `hash` builtin's table. `_pathHits`
	// counts how often each entry ran a program, for bash's `hits command` listing (2026-10-08).
	private readonly Dictionary<string, string> _pathHash = [];
	private readonly Dictionary<string, int> _pathHits = [];

	public void HashClear() { _pathHash.Clear(); _pathHits.Clear(); _pinned.Clear(); }
	private string? _pathHashFor;   // the PATH value the hash table was built for
	/// <summary>`hash -p PATH NAME`: pinned for this PATH (taken as the table's first, so the next lookup keeps it).</summary>
	public void HashSetPath(string name, string path)
		{
		var pathValue = _env.Get("PATH");
		if (!ReferenceEquals(pathValue, _pathHashFor) && pathValue != _pathHashFor) { HashClear(); _pathHashFor = pathValue; }
		_pathHash[name] = path; _pathHits[name] = 0; _pinned.Add(name);
		}
	// names `hash -p` set explicitly (not remembered lookups): such a name runs its program even where C#Bash has it
	// in-process, as bash runs a hashed program; bash's own builtins excepted (2026-10-30, esdk-a2: `hash -p .../diff.exe
	// diff` was recorded but the in-process diff ran; DECISIONS' LOW "hash -p /abs name not obeyed")
	private readonly HashSet<string> _pinned = [];
	internal bool HashPinned(string name) => _pinned.Contains(name) && Array.IndexOf(Builtins.BashBuiltinNames, name) < 0;
	/// <summary>`hash -d name`: this shell's entry and the remembered one (CommandMap).</summary>
	public bool HashDelete(string name)
		{
		_pathHits.Remove(name);
		_rememberedMisses.Remove(name);
		bool remembered = CommandMap.Forget(Fallbacks.SearchPath(_env.Get("PATH")), PathExt, name);
		_pinned.Remove(name);
		return _pathHash.Remove(name) | remembered;
		}
	/// <summary>`hash -r`: this shell's table and everything remembered for this PATH (CommandMap).</summary>
	public void HashReset()
		{
		HashClear();
		_rememberedMisses.Clear();
		CommandMap.Clear(Fallbacks.SearchPath(_env.Get("PATH")), PathExt);
		}

	// names whose lookup in this shell was answered by a remembered miss: their "not found" says so
	private readonly HashSet<string> _rememberedMisses = [];
	/// <summary>The note a "not found" carries when the answer was a remembered miss (the architect: "say so in
	/// the error"), else "".</summary>
	public string MissNote(string name) => _rememberedMisses.Contains(name) ? " (remembered miss: hash -r searches again)" : "";
	private static string PathExt => Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD";

	/// <summary>PS4 for a trace line, expanded as bash expands it: parameters, arithmetic and command substitution
	/// as inside "…" (quotes literal), with no trace of its own and `$?` kept (it printed raw: `+ $LINENO: echo hi`,
	/// 2026-10-17). Not done: prompt escapes (`\u`, `\w`); a failed expansion leaves PS4 as written.</summary>
	private string XtracePrefix()
		{
		var ps4 = _env.Get("PS4");
		if (ps4.IndexOfAny(['$', '`', '\\']) >= 0) ps4 = ExpandPs4(ps4);   // the default `+ ` has nothing to expand
		// its first character once more per level of command substitution, as bash: `++ cmd` inside $( ) (2026-10-17)
		return XtraceDepth > 0 && ps4.Length > 0 ? new string(ps4[0], XtraceDepth) + ps4 : ps4;
		}

	/// <summary>How many command substitutions deep this shell runs (set -x's `++`); pipeline stages and jobs inherit it.</summary>
	internal int XtraceDepth;

	private string ExpandPs4(string ps4)
		{
		Options.XTrace = false;   // a $( ) in PS4 traced itself, expanding PS4 again
		try     { return ExpandPrompt(ps4); }
		finally { Options.XTrace = true; }
		}

	/// <summary>A prompt string as bash expands one (PS1, PS2, PS4, `${x@P}`): its escapes (`\s`, `\v`, `\u`, `\w`, …)
	/// decoded and protected, then the shell's own expansion of it as a double-quoted word (`$v`, `${v:-w}`, `$( )`,
	/// `` ` ` ``, `$(( ))`), $? kept. <paramref name="decoder"/> carries the interactive shell's history and command
	/// numbers (`\!`, `\#`). The interactive prompt expanded only `$v` and `${v}` (2026-11-29, bugs list 27).</summary>
	public string ExpandPrompt(string ps, Bash.IO.PromptExpander? decoder = null)
		{
		if (ps.Contains('\\'))
			ps = (decoder ?? new Bash.IO.PromptExpander(_env, () => (History?.Count ?? 0) + 1, () => (History?.Count ?? 0) + 1)).DecodeForExpansion(ps);
		var status = _env.LastExitCode;
		try     { return _expander.ExpandToString(new Word([new DoubleQuotedPart(Parser.Parser.ParseDoubleQuotedText(ps))])); }
		catch (FatalShellException ex) when (ex.ExpansionError) { return ps; }
		finally { _env.LastExitCode = status; }
		}

	/// <summary>One line of set -x output, under PS4: to the descriptor BASH_XTRACEFD names when it is open, else stderr,
	/// as bash (it was ignored: red team F11, 2026-10-19).</summary>
	private void Xtrace(string text)
		{
		var line = XtracePrefix() + text;
		if (_env.Get("BASH_XTRACEFD") is { Length: > 0 } fdText
		    && int.TryParse(fdText, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int fd) && fd != 2)
			{
			if (fd == 1) { Console.Out.WriteLine(line); return; }
			if (fd > 2 && FdForOtherUse(fd) is { CanWrite: true } s)
				{
				try { s.Write(ShellEncoding.Utf8.GetBytes(line + "\n")); s.Flush(); return; }
				catch (IOException) { }
				}
			}
		Console.Error.WriteLine(line);
		}

	/// <summary>A word as bash's xtrace prints it: '' when empty; single quotes when it holds a shell metacharacter (bash's
	/// sh_contains_shell_metas: blanks, quotes, backslash, `|&amp;;()&lt;&gt;!{}*[?]^$` and backquote, `~` first or after
	/// `=`/`:`, `#` first), a `'` written '\''; $'…' when it holds another control character; else as it is. Words
	/// printed raw until 2026-10-17 (`+ echo a b` for 'a b').</summary>
	internal static string XtraceWord(string w)
		{
		if (w.Length == 0) return "''";
		bool control = false;
		for (int i = 0; i < w.Length; i++)
			{
			char c = w[i];
			switch (c)
				{
				case ' ': case '\t': case '\n': case '\'': case '"': case '\\': case '|': case '&': case ';': case '(': case ')':
				case '<': case '>': case '!': case '{': case '}': case '*': case '[': case '?': case ']': case '^': case '$': case '`':
					return "'" + w.Replace("'", "'\\''") + "'";
				case '~': if (i == 0 || w[i - 1] is '=' or ':') return "'" + w.Replace("'", "'\\''") + "'"; break;
				case '#': if (i == 0) return "'" + w.Replace("'", "'\\''") + "'"; break;
				default: if (char.IsControl(c)) control = true; break;
				}
			}
		return control ? PrintfFormatter.ShellQuote(w) : w;
		}

	/// <summary>An assignment's value as xtrace prints it (bash's xtrace_print_assignment): empty stays empty.</summary>
	private static string XtraceValue(string v) => v.Length == 0 ? "" : XtraceWord(v);

	/// <summary>A variable name (letters, digits, `_`, not starting with a digit).</summary>
	private static bool IsAssignmentName(string s) =>
		s.Length > 0 && (char.IsAsciiLetter(s[0]) || s[0] == '_') && s.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

	/// <summary>A command name that is a path, never searched on PATH: a slash, a backslash, or a drive (`F:x` is in
	/// F:'s current directory: Path.Combine dropped the PATH entry, and the map kept `F:x`, 2026-10-17). Any other
	/// colon is no path: `ads:bar.exe` is an NTFS stream, and taken as a path it ran from the cwd (red team).</summary>
	private static bool IsPathName(string name) =>
		name.AsSpan().IndexOfAny('/', '\\') >= 0 || (name.Length >= 2 && name[1] == ':' && char.IsAsciiLetter(name[0]));

	/// <summary>The WSL step (Fallbacks, 2026-11-11): <paramref name="name"/> run in WSL, through its sh, which runs the
	/// program only when it is a FILE there (`command -v` gives a path), else prints this shell's own "command not
	/// found" and exits 127: WSL's own miss is exit 1, like any failure (measured). wsl.exe gets PATH cut to System32 (a
	/// start was 579 ms with this machine's PATH, 149 ms without, and quiet) and its arguments' paths in Linux form
	/// (csPath, PathTarget.Linux: `/c/x` and `F:/x` as `/mnt/.../x`), converted here, so MSYS_NO_PATHCONV keeps the launch
	/// from converting them again. WSL reads stdin even for a tool that does not (measured): documented.
	/// A caller handing on a request (a builtin's, a refusing program's) gives its own answer for a miss in
	/// <paramref name="miss"/> and <paramref name="missStatus"/>: "command not found" for a tool that is right here was
	/// the wrong answer (KNOWN_ISSUES, jq's `def` on guy-windows11, 2026-11-17). The script prints it, so a miss costs no
	/// second WSL start and is never guessed from a status (a real tool can exit 127: xargs).</summary>
	internal int RunInWsl(string wsl, string name, List<string> args, List<(string, string)> tempAssign,
		List<Redirect> redirects, bool clearEnv = false, IReadOnlyCollection<string>? unsetEnv = null,
		string? miss = null, int missStatus = 127)
		{
		// WSL starts in `/` and goes to the shell's folder only to run a tool it has: started there, WSL held the folder
		// for a moment after a miss, so the script's next `rm -rf` of it failed ("being used by another process")
		const string Script = "p=$(command -v \"$1\" 2>/dev/null); case $p in /*) cd \"$2\" || exit 126; shift 3; exec \"$p\" \"$@\";; esac; printf '%s\\n' \"$0\" >&2; exit \"$3\"";
		var spawn = new List<string> { "--cd", "/", "-e", "sh", "-c", Script, miss ?? $"{ErrorPrefix}{name}: command not found", name,
			csPath.InArgument(_env.Cwd, PathTarget.Linux), missStatus.ToString(System.Globalization.CultureInfo.InvariantCulture) };
		spawn.AddRange(args.Select(a => csPath.InArgument(a, PathTarget.Linux)));
		// WSLENV cleared (the architect, 2026-11-12, "yes; go"): a fallback tool is a generic Linux tool, and a WSLENV naming a
		// path WSL cannot translate (this machine's ESDK variables on X:) printed "wsl: Failed to translate ..." first on
		// every start, so every name found nowhere did; the user's own wsl calls keep it
		var env = new List<(string, string)>(tempAssign) { ("PATH", Environment.SystemDirectory.Replace('\\', '/')), ("MSYS_NO_PATHCONV", "1"), ("WSLENV", "") };
		// wsl.exe itself starts in System32: a WSL helper it leaves running a moment kept the shell's folder open
		// (measured: the next `rm -rf` of it failed even after a miss); the sh above goes to the folder itself
		_launchDir = Environment.SystemDirectory;
		try { return ExecExternal(wsl, spawn, env, redirects, clearEnv, unsetEnv); }
		finally { _launchDir = null; }
		}

	/// <summary>A working folder for the next launch in place of the shell's (RunInWsl only); per thread, as pipeline
	/// stages launch on their own.</summary>
	[ThreadStatic] private static string? _launchDir;

	/// <summary>"command not found" (127) for a name that never reaches the launcher, its redirects made first, as
	/// bash's child makes them before it reports (`nope > f` creates f).</summary>
	private int NotFound(string name, List<Redirect> redirects, string what = "command not found", int status = 127)
		{
		using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
		Console.Error.WriteLine($"{ErrorPrefix}{name}: {what}");
		// a bash builtin (or `coproc`) C#Bash lacks: a request it did not service (Unserviced, 2026-10-27)
		if (status == 127 && Builtins.NotImplemented(name)) Unserviced.Log(name, name, $"{name}: {what}", null, $"not implemented: {what}, exit {status}");
		return status;
		}

	/// <summary>A file name Win32 cannot hold as written: it drops a trailing dot or space, so `s1.` opened s1.</summary>
	private static bool DotOrSpaceEnding(string leaf) => leaf.Length > 0 && leaf is not "." and not ".." && leaf[^1] is '.' or ' ';

	/// <summary>True when a directory on the way to <paramref name="path"/> is a file (bash's ENOTDIR).</summary>
	private static bool RunsThroughAFile(string path) => ShellFile.ThroughAFile(path);

	/// <summary>Where a bare name C#Bash did not find on PATH may still be: C#Bash's own folder, System32 and the
	/// Windows folder, `.exe` appended as Windows' launcher did (which also searched the cwd and the process PATH:
	/// never again, 2026-10-17). `cmd` on an empty PATH runs from here.</summary>
	private static string? FallbackProgram(string name)
		{
		if (Path.HasExtension(name) && !IsProgramFile(name)) return null;
		var file = Path.HasExtension(name) ? name : name + ".exe";
		foreach (var dir in new[] { AppContext.BaseDirectory, Environment.SystemDirectory, Environment.GetFolderPath(Environment.SpecialFolder.Windows) })
			{
			try { if (dir.Length > 0 && Path.Combine(dir, file) is var p && File.Exists(p)) return p; }
			catch { }
			}
		return null;
		}

	/// <summary>A path made full against this shell's own cwd (`\x` and `C:x` too: they took the process cwd's drive).</summary>
	private string FromShellCwd(string p) => csPath.FullAgainst(p, _env.Cwd);

	/// <summary>A PATH entry as searched: where to look, and whether it moves with the cwd (relative, `\x`, `C:x`), in
	/// which case it is answered as written and never remembered. The form is translated first: `~/x` was looked up in
	/// the profile but answered `~/x`, which the launcher then joined to the cwd, so a copy planted there ran; `/f/x`
	/// was looked up as F:\f\x (red team, 2026-10-17).</summary>
	internal static (string At, bool Relative) PathEntry(string d)
		{
		// `~` in a PATH entry is $HOME (the profile when HOME is unset or empty), as bash expands it at search time
		if (d == "~" || d.StartsWith("~/", StringComparison.Ordinal) || d.StartsWith("~\\", StringComparison.Ordinal))
			d = csPath.Of(ShellEnvironment.TildeHome(ShellEnvironment.Active?.Get("HOME") ?? "")).Form + d[1..];
		var form = d.Length > 0 && d[0] == '/' ? csPath.Of(d).Form : d;
		bool rel = !Path.IsPathFullyQualified(form);
		return (rel ? csPath.Of(d).ForFiles : form, rel);
		}

	/// <summary>A program extension (.com .exe .bat .cmd): CreateProcess runs it, so it is never read as a script. A
	/// `.js` with a `#!` line is a script now (it was taken for a program and refused, 2026-10-18).</summary>
	private static bool IsProgramFile(string path) => FileTests.IsProgramExtension(Path.GetExtension(path));
	public IReadOnlyDictionary<string, string> HashTable => _pathHash;
	public int HashHits(string name) => _pathHits.GetValueOrDefault(name);
	public void HashHit(string name) { if (_pathHash.ContainsKey(name)) _pathHits[name] = HashHits(name) + 1; }

	/// <summary>Resolve a bare command name against PATH (+PATHEXT on Windows). Returns the
	/// full path (cached on success), or null if it already contains a path separator or
	/// isn't found — callers then fall back to the OS launcher's own PATH search.</summary>
	/// <param name="pathOverride">A temporary `PATH=… cmd`: searched for this command only and not hashed,
	/// as bash does. Otherwise the shell's own PATH (ShellEnvironment.CurrentPath), whose hash is reset
	/// whenever that value is not the one it was built for (a subshell's PATH, restored).</param>
	/// <param name="probe">`hash name`: the one lookup that records a miss and obeys an earlier process's.</param>
	/// <param name="searchList">The override is already a search list (NextProgram's: the chain without the refusing
	/// program's folder), searched as it is: composed again, it got this shell's own folder back first, so a refusing
	/// program in it was found as its own "next" and nothing was run again (956, caught by unix_tools_order).</param>
	public string? ResolveOnPath(string name, string? pathOverride = null, bool probe = false, bool searchList = false)
		{
		if (name.Length == 0 || IsPathName(name) || name.Contains(':')) return null;   // a colon: a stream, never a file
		if (DotOrSpaceEnding(name)) return null;   // Win32 would drop it and find `s1` for `s1.` (2026-10-17)
		string pathValue;
		if (pathOverride is null)
			{
			pathValue = _env.Get("PATH");
			if (!ReferenceEquals(pathValue, _pathHashFor) && pathValue != _pathHashFor) { HashClear(); _pathHashFor = pathValue; }
			if (_pathHash.TryGetValue(name, out var hit)) return hit;
			}
		else pathValue = pathOverride;
		var pathExtValue = PathExt;
		// the configured folders of Unix tools and PATH, in the configured order (Fallbacks, 2026-11-11); PATH itself
		// when no folder is configured. Read here, at the first lookup, never at startup.
		if (!searchList) pathValue = Fallbacks.SearchPath(pathValue);
		// remembered answers (CommandMap): every lookup uses a hit after one existence probe; only `hash name`
		// obeys a miss, and only one an earlier process recorded (DECISIONS 2026-10-16 "only `hash` records and
		// obeys misses"): anything else searches, as bash
		if (pathOverride is null)
			{
			if (CommandMap.Hit(pathValue, pathExtValue, name) is { } known)
				{
				if (File.Exists(known) && FileTests.IsExecutable(known)) { _pathHash[name] = known; return known; }
				CommandMap.Forget(pathValue, pathExtValue, name);   // moved, removed, or no longer runs: search again
				}
			else if (probe && CommandMap.EarlierMiss(pathValue, pathExtValue, name)) { _rememberedMisses.Add(name); return null; }
			_rememberedMisses.Remove(name);   // this answer comes from a search
			}
		// PATHEXT says which extensions a bare name is tried with; only a program extension can be a match (2026-10-18)
		var pathExt = pathExtValue.Split(';', StringSplitOptions.RemoveEmptyEntries).Where(FileTests.IsProgramExtension).ToArray();
		var dirs = csPath.ListEntries(pathValue);   // either form (2026-10-31: $PATH is `/c/x:/f/y`)
		bool hasExt = Path.HasExtension(name);
		string? cannotRun = null;   // bash: the first match it cannot run is the answer when no later one can
		bool cannotRunRelative = false;
		foreach (var d in dirs)
			{
			try
				{
				// a relative PATH entry is relative to THIS shell's directory (a job's, a stage's): looked in there,
				// answered relative as bash prints it, and never remembered, as its answer moves with the cwd (a
				// background job ran its parent's program, 2026-10-17)
				var (at, rel) = PathEntry(d);
				var bare = Path.Combine(at, name);
				// a match counts if it runs by C#Bash's `-x` (a PATHEXT extension, .sh, or #!): a data file
				// named like the command stopped the search with "Permission denied" (2026-10-17)
				if (File.Exists(bare))
					{
					if (FileTests.IsExecutable(bare)) return Found(rel ? Path.Combine(d, name) : bare, rel);
					if (cannotRun is null) { cannotRun = rel ? Path.Combine(d, name) : bare; cannotRunRelative = rel; }
					}
				if (!hasExt)
					foreach (var ext in pathExt)
						{
						var p = Path.Combine(at, name + ext);
						// the on-disk name: it is the child's argv[0] (`bash.EXE` until 2026-10-11; Git
						// Bash passes `Bash.exe`), once per name (cached)
						if (File.Exists(p)) return Found(rel ? Path.Combine(d, name + ext) : ShellFile.OnDiskName(p), rel);
						}
				}
			catch { }
			}
		if (cannotRun is not null)
			{
			if (pathOverride is null && !cannotRunRelative) _pathHash[name] = cannotRun;   // hashed, as bash; the map keeps only what passes -x
			return cannotRun;
			}
		if (pathOverride is null && probe) CommandMap.Record(pathValue, pathExtValue, name, "");
		return null;

		string Found(string p, bool relative)
			{
			if (pathOverride is null && !relative) { _pathHash[name] = p; CommandMap.Record(pathValue, pathExtValue, name, p); }
			return p;
			}
		}

	/// <summary>Every match for <paramref name="name"/> on the shell's PATH that can run, in PATH order (`type -a`): the
	/// name itself if it runs, then its first PATHEXT form, per entry; relative entries from this shell's directory.</summary>
	public List<string> AllOnPath(string name)
		{
		var found = new List<string>();
		if (name.Length == 0 || IsPathName(name) || name.Contains(':')) return found;
		var pathExt = PathExt.Split(';', StringSplitOptions.RemoveEmptyEntries).Where(FileTests.IsProgramExtension).ToArray();
		bool hasExt = Path.HasExtension(name);
		foreach (var d in csPath.ListEntries(Fallbacks.SearchPath(_env.Get("PATH"))))   // the configured folders too (Fallbacks)
			{
			try
				{
				var (at, rel) = PathEntry(d);
				var bare = Path.Combine(at, name);
				if (File.Exists(bare) && FileTests.IsExecutable(bare)) found.Add(rel ? Path.Combine(d, name) : bare);
				if (hasExt) continue;
				foreach (var ext in pathExt)
					{
					var p = Path.Combine(at, name + ext);
					if (File.Exists(p)) { found.Add(rel ? Path.Combine(d, name + ext) : ShellFile.OnDiskName(p)); break; }
					}
				}
			catch { }
			}
		return found;
		}

	/// <summary>Run a single command (name + already-expanded args) through the normal
	/// builtin → function → external dispatch, with no redirects. Used by builtins that
	/// invoke other commands (e.g. <c>xargs</c>). Output goes to the current Console/pipe.</summary>
	public int RunCommand(string name, List<string> args) => RunCommand(name, args, false, [], false);

	/// <summary>Whether RunCommand runs this name in the shell (a function or builtin), with no command line to start.</summary>
	internal bool RunsInProcess(string name) => _functions.ContainsKey(UnixBinName(name)) || (Builtins.Has(UnixBinName(name)) && !HashPinned(UnixBinName(name)));

	/// <summary>Run a command on the calling thread with <paramref name="job"/> as the current
	/// job, so an external child it spawns is recorded in <see cref="BackgroundJob.ChildPid"/>
	/// (used by `timeout` to kill the child on expiry).</summary>
	public int RunAsJob(BackgroundJob job, string name, List<string> args)
		{
		var prev = _currentJob;
		_currentJob = job;
		try { return RunCommand(name, args); }
		finally { _currentJob = prev; }
		}

	/// <summary>Dispatch with control over function lookup (`command`), extra environment
	/// (`env VAR=x cmd`), a cleared environment (`env -i`) and removed names (`env -u NAME`).</summary>
	public int RunCommand(string name, List<string> args, bool skipFunctions,
		List<(string, string)> extraEnv, bool clearEnv, IReadOnlyCollection<string>? unsetEnv = null)
		{
		name = UnixBinName(name);
		bool function = !skipFunctions && _functions.ContainsKey(name);
		if (!function && (!Builtins.Has(name) || HashPinned(name))) return ExecExternal(name, args, extraEnv, [], clearEnv, unsetEnv);
		// In process, `env -i` / `env -u NAME` act on what the command sees as its environment, the
		// exported names (printenv, env, the children it starts): unexported for the duration. They
		// reached only external programs until 2026-10-08, so `env -i printenv` printed everything.
		var hidden = (clearEnv ? _env.ExportedNames : unsetEnv ?? []).Where(_env.IsExported).ToList();
		foreach (var n in hidden) _env.Unexport(n);
		try
			{
			using var t = ApplyTempAssignments(extraEnv);
			if (function) return ExecFunction(_functions[name], args);
			return _builtins.TryExecute(name, args, out int code) ? code : 127;
			}
		finally { foreach (var n in hidden) _env.Export(n); }
		}

	/// <summary>Run the PATH external `name` (never a builtin or function) with the current
	/// in-process redirects in effect — used when a coreutil defers an unsupported option.</summary>
	public int RunExternal(string name, List<string> args) => ExecExternal(name, args, [], []);

	/// <summary>`builtin name args`: the builtin only.</summary>
	public int RunBuiltin(string name, List<string> args)
		{
		if (!Builtins.Has(name)) { Console.Error.WriteLine($"{ErrorPrefix}builtin: {name}: not a shell builtin"); return 1; }
		return _builtins.TryExecute(name, args, out int code) ? code : 1;
		}

	/// <summary>Kind of a command name for `type -t` / `command -v`: alias, keyword, function,
	/// builtin, file (with its path), or null.</summary>
	public (string kind, string? path)? Classify(string name, bool skipAliases = false, bool skipFunctions = false)
		{
		if (!skipAliases && Aliases.ContainsKey(name)) return ("alias", null);
		if (Keywords.Contains(name)) return ("keyword", null);
		if (!skipFunctions && _functions.ContainsKey(name)) return ("function", null);
		if (Builtins.Has(name)) return ("builtin", null);
		if (IsPathName(name))
			{
			var p = csPath.Of(name).ForFiles;
			return File.Exists(p) ? ("file", name) : null;
			}
		var found = ResolveOnPath(name);
		return found is not null ? ("file", found) : null;
		}

	// ── external process ──────────────────────────────────────────────────────

	/// <summary>
	/// True if <paramref name="name"/> names an existing script file we should run via
	/// an interpreter rather than CreateProcess: a file beginning with <c>#!</c>, or a
	/// <c>.sh</c> file. Returns the resolved path and the shebang text (after <c>#!</c>,
	/// empty when there's no shebang). Native executables (no #!, not .sh) return false
	/// so normal process launch handles them.
	/// </summary>
	private static bool TryResolveScriptFile(string name, bool byPath, out string path, out string shebang, out bool binary)
		{
		path = ""; shebang = ""; binary = false;
		var p = csPath.Of(name).ForFiles;
		if (!File.Exists(p)) return false;

		string first;
		try { using var sr = new System.IO.StreamReader(p, ShellEncoding.Utf8); first = sr.ReadLine() ?? ""; }
		catch { return false; }

		bool hasShebang = first.StartsWith("#!", StringComparison.Ordinal);
		bool isShExt    = p.EndsWith(".sh", StringComparison.OrdinalIgnoreCase);
		// A file named BY PATH that is not a Windows program runs as a shell script: bash's fallback for an executable
		// with no #! (ENOEXEC), and msys's; binary content (a NUL before the first newline in its first 80 bytes, bash's
		// test) is refused instead. It was "Permission denied" (2026-10-30, esdk-a2: an msys build's no-#! script). A
		// bare name found on PATH is not run so, though msys does (ruled 2026-10-30: add a #! line to the file).
		if (!hasShebang && !isShExt && (!byPath || IsProgramFile(p) || (binary = LooksBinary(p)))) return false;

		path    = p;
		shebang = hasShebang ? first[2..].Trim() : "";
		return true;
		}

	/// <summary>`/bin/NAME` or `/usr/bin/NAME` when that folder is not on the drive: NAME, a builtin first and then PATH,
	/// as a #! line already resolves its interpreter. msys build scripts call `/bin/sed`; it was "No such file or
	/// directory", 127 (2026-10-30, esdk-a2). A real folder of that name is left alone.</summary>
	private static string UnixBinName(string name)
		{
		int at = name.StartsWith("/bin/", StringComparison.Ordinal) ? 5 : name.StartsWith("/usr/bin/", StringComparison.Ordinal) ? 9 : 0;
		if (at == 0 || at == name.Length || name.IndexOf('/', at) >= 0) return name;
		try { if (Directory.Exists(csPath.Of(name[..(at - 1)]).ForFiles)) return name; } catch { return name; }
		return name[at..];
		}

	private static bool LooksBinary(string path)
		{
		try
			{
			using var fs = ShellFile.OpenRead(path);
			Span<byte> head = stackalloc byte[80];
			int n = fs.Read(head);
			for (int i = 0; i < n; i++) { if (head[i] == '\n') return false; if (head[i] == 0) return true; }
			return false;
			}
		catch { return false; }
		}

	/// <summary>Resolve a shebang body to (interpreter, extra-args), honoring
	/// <c>/usr/bin/env CMD</c> (where the real interpreter is CMD).</summary>
	private static (string interp, List<string> args) ResolveInterpreter(string shebang)
		{
		if (shebang.Length == 0) return ("", []);
		var parts = shebang.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		if (Path.GetFileName(parts[0]) == "env" && parts.Length > 1)
			{
			// env's -S (split string; the line is split into words here already): `#!/usr/bin/env -S bash -e` took `-S`
			// for the interpreter, "/usr/bin/env: '-S': No such file or directory", 127 (red team F9, 2026-10-19)
			int k = 1;
			if (parts[1] is "-S" or "--split-string") k = 2;
			else if (parts[1].StartsWith("--split-string=", StringComparison.Ordinal)) parts[1] = parts[1]["--split-string=".Length..];
			else if (parts[1].StartsWith("-S", StringComparison.Ordinal)) parts[1] = parts[1][2..];
			if (k < parts.Length && parts[k].Length > 0) return (parts[k], [.. parts[(k + 1)..]]);
			}
		return (parts[0], [.. parts[1..]]);
		}

	/// <summary>What a `#!` line's options tell bash or sh (`#!/bin/bash -e`, `#!/usr/bin/env -S bash -eu`, `-o pipefail`,
	/// `-O extglob`), as `set` and `shopt` arguments; invocation-only ones (--norc, -l, -i) mean nothing here. They were
	/// dropped: a `#!/bin/bash -e` script run as a command went on past a failure, rc 0 (2026-10-19, beside red team F9).</summary>
	private static (List<string> Set, List<string> Shopt) ShebangOptions(List<string> args)
		{
		var set = new List<string>(); var shopt = new List<string>();
		for (int i = 0; i < args.Count; i++)
			{
			var a = args[i];
			if (a is "-o" or "+o" && i + 1 < args.Count) { set.Add(a); set.Add(args[++i]); }
			else if (a is "-O" or "+O" && i + 1 < args.Count) { shopt.Add(a == "-O" ? "-s" : "-u"); shopt.Add(args[++i]); }
			else if (a.Length > 1 && a[0] is '-' or '+' && a[1..].All(c => "abefhkmnptuvxBCEHPT".Contains(c))) set.Add(a);
			}
		return (set, shopt);
		}

	/// <summary>Run <paramref name="command"/> in a fresh child shell, as `sh -c` would (sed's `e`, bugs list 21): it gets the
	/// exported variables and functions and the cwd, and its `cd` and assignments are its own; its stdout is captured and
	/// returned. In-process: no process start per line.</summary>
	public string RunChildCapturing(string command)
		{
		var child = new Evaluator();
		foreach (var (k, v) in _env.GetExportedVars()) { child._env.Set(k, v); child._env.Export(k); }
		foreach (var n in _exportedFunctions)
			if (_functions.TryGetValue(n, out var fd)) { child._functions[n] = fd; child._exportedFunctions.Add(n); }
		child._env.SetArg0("sh");
		child._env.AdoptCwd(_env);
		child._env.Set("PWD", child._env.Cwd);
		var captured = new System.Text.StringBuilder();
		var saved = ConsoleMux.Capture();
		using var sw = new System.IO.StringWriter(captured, System.Globalization.CultureInfo.InvariantCulture) { NewLine = "\n" };
		ConsoleMux.SetOut(sw); ConsoleMux.Raw = null; ConsoleMux.Capturing = true;
		try   { child.RunString(command, origin: "sh"); }
		catch (ExitException) { }
		finally { sw.Flush(); ConsoleMux.Apply(saved); _env.ReassertProcessCwd(); }
		return captured.ToString();
		}

	/// <summary>Run a bash/sh script in a fresh child shell (approximates a forked
	/// subprocess: inherits exported vars, isolated mutations). <c>exit</c> ends the
	/// script, not us.</summary>
	private int RunScriptInProcess(string arg0, string path, List<string> args, List<string>? shebangArgs = null)
		{
		var child = new Evaluator();
		foreach (var (k, v) in _env.GetExportedVars()) { child._env.Set(k, v); child._env.Export(k); }
		foreach (var n in _exportedFunctions)   // what a bash child gets through its environment
			if (_functions.TryGetValue(n, out var fd)) { child._functions[n] = fd; child._exportedFunctions.Add(n); }
		child._env.SetArg0(arg0);
		child._env.SetPositionals(args);
		if (shebangArgs is { Count: > 0 })
			{
			var (set, shopt) = ShebangOptions(shebangArgs);
			if (set.Count > 0) child.RunBuiltin("set", set);
			for (int i = 0; i + 1 < shopt.Count; i += 2) child.RunBuiltin("shopt", [shopt[i], shopt[i + 1]]);
			}
		child.EnterScriptFile(arg0);
		child._env.AdoptCwd(_env);   // starts where we are; its `cd` must not move us (it did, 2026-10-03)
		child._env.Set("PWD", child._env.Cwd);
		try   { return child.RunString(ShellEncoding.ReadAllText(path), origin: arg0, mainLoop: true); }
		catch (ExitException ex) { return ex.Code; }
		finally { _env.ReassertProcessCwd(); }   // the child may have moved the process cwd we own
		}

	// how many #! interpreters deep the current launch is; real chains are one or two (`#!/usr/bin/env node`)
	private int _interpreterDepth;
	private const int MaxInterpreterDepth = 8;

	// ── the refusal protocol (RULED 2026-11-15, DECISIONS "the refusal protocol") ─────────────────────────────
	// A program in ~/.bash/bin that cannot serve a request says so before reading or writing anything: exit 127,
	// nothing on stdout or stderr. The command is then run again from scratch with the next program of that name in
	// unix-tools (~/.bash/bin left out): same arguments, same redirections, the same unread stdin (a pipeline stage's
	// comes back by the give-back, a file is shared at its offset, a here-document is kept as expanded).
	[ThreadStatic] private static string? t_ranProgram;      // the program the last ExecExternalOnce started (a bare name's)
	[ThreadStatic] private static bool t_ranUnreplayable;     // its stdin was an in-process stream with no give-back
	[ThreadStatic] private static Dictionary<Redirect, string>? t_hereBodies;   // here-documents as expanded, for a rerun

	private int ExecExternal(string name, List<string> args,
		List<(string, string)> tempAssign, List<Redirect> redirects, bool clearEnv = false,
		IReadOnlyCollection<string>? unsetEnv = null)
		{
		var savedBodies = t_hereBodies;
		t_hereBodies = redirects.Count > 0 && redirects.Exists(r => r.Kind is RedirectKind.Heredoc or RedirectKind.HeredocStrip or RedirectKind.HereString)
			? new Dictionary<Redirect, string>(ReferenceEqualityComparer.Instance) : null;
		try
			{
			int rc = ExecExternalOnce(name, args, tempAssign, redirects, clearEnv, unsetEnv);
			if (rc != 127 || t_ranProgram is not { } ran || !Reruns(ran)) return rc;
			if (t_ranUnreplayable) return Refused(name, ran, redirects, "its input was already given to it");
			if (NextProgram(name, ran) is { } next)
				return ExecExternalOnce(name, args, tempAssign, redirects, clearEnv, unsetEnv, program: next);
			// WSL without the tool answers as no next program does, not "command not found"
			if (Fallbacks.Wsl is { } wsl) return RunInWsl(wsl, name, args, tempAssign, redirects, clearEnv, unsetEnv, RefusedText(name, ran, null), 127);
			return Refused(name, ran, redirects, null);
			}
		finally { t_hereBodies = savedBodies; }
		}

	/// <summary>A here-document's or here-string's body, expanded once per command: a rerun reuses it, so a `$( )`
	/// in it does not run twice.</summary>
	private string HereBody(Redirect r)
		{
		if (t_hereBodies is { } kept && kept.TryGetValue(r, out var body)) return body;
		body = ExpandRedirectBody(r.Target);
		if (t_hereBodies is { } keep) keep[r] = body;
		return body;
		}

	private static bool InBashBin(string program)
		{
		if (Unserviced.Folder is not { } home) return false;
		var dir = Path.GetDirectoryName(Path.GetFullPath(program));
		return dir is not null && string.Equals(Path.TrimEndingDirectorySeparator(dir), Path.GetFullPath(Path.Combine(home, "bin")), StringComparison.OrdinalIgnoreCase);   // both in one form (home may be F:/x)
		}

	/// <summary>Whether a 127 from <paramref name="program"/>, started by a bare name, is a refusal run again: a program in
	/// ~/.bash/bin other than C#Bash itself. bash and sh there are the installer's C#Bash, whose 127 is a script's "not
	/// found", an answer: `bash -c 'x; exit 127'` ran twice (2026-11-16).</summary>
	private static bool Reruns(string program)
		=> InBashBin(program) && Path.GetFileNameWithoutExtension(program) is var n
		   && !n.Equals("bash", StringComparison.OrdinalIgnoreCase) && !n.Equals("sh", StringComparison.OrdinalIgnoreCase);

	/// <summary>The refusal protocol's mark (RULED 2026-11-16 with Wombat, "silent only on C#Bash's marked calls"): set to
	/// 1 for a program only where C#Bash will run the command again on its 127, and removed for every other child, an
	/// inherited one included, unless the mark is written on the command itself (885); a program refuses in silence only
	/// when it has it.</summary>
	internal const string RerunMark = "BASH_RERUN_ON_127";

	/// <summary>The next program named <paramref name="name"/> in unix-tools' folders and PATH, the refusing program's
	/// folder left out.</summary>
	private string? NextProgram(string name, string refused)
		{
		var skip = Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(Path.GetFullPath(refused)) ?? "");
		var dirs = csPath.ListEntries(Fallbacks.SearchPath(_env.Get("PATH")))
			.Where(d => !string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(csPath.Of(d).ForFiles)), skip, StringComparison.OrdinalIgnoreCase));
		var path = string.Join(";", dirs);
		return path.Length == 0 ? null : ResolveOnPath(name, path, searchList: true);
		}

	private int Refused(string name, string program, List<Redirect> redirects, string? why)
		{
		using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
		Console.Error.WriteLine(RefusedText(name, program, why));
		return 127;
		}

	private string RefusedText(string name, string program, string? why) => why is null
		? $"{ErrorPrefix}{name}: {csPath.FromNative(program).Shell} does not serve this request, and unix-tools has no other"
		: $"{ErrorPrefix}{name}: {csPath.FromNative(program).Shell} does not serve this request; not run again: {why}";

	private int ExecExternalOnce(string name, List<string> args,
		List<(string, string)> tempAssign, List<Redirect> redirects, bool clearEnv = false,
		IReadOnlyCollection<string>? unsetEnv = null, string? program = null)
		{
		// `PATH=… cmd`: bash finds cmd on that PATH (it was looked up on the shell's own until 2026-10-11)
		string? tempPath = null;
		foreach (var (n, v) in tempAssign) if (n == "PATH") tempPath = csPath.ShellList(v);
		bool bare  = !IsPathName(name);
		t_ranProgram = null;
		var  found = program ?? (bare ? ResolveOnPath(name, tempPath) : null);   // cached full path, else OS resolves; a refusal's rerun names its program
		if (bare && tempPath is null && program is null) HashHit(name);
		// a bare name with a colon is an NTFS stream, never a program: Windows' launcher found `ads:bar.exe` in the
		// current directory (red team, 2026-10-17); bash looks it up on PATH and finds nothing
		if (bare && name.Contains(':')) return NotFound(name, redirects);
		// Win32 drops a trailing dot or space: `s1.` and `./s1.` ran s1, where bash finds no such file (2026-10-17)
		if (!bare && DotOrSpaceEnding(Path.GetFileName(name.TrimEnd('/', '\\')))) return NotFound(name, redirects, "No such file or directory");
		// a path through a file is bash's ENOTDIR, asked before anything runs: Windows drops a trailing `/.`, so
		// `hostname.exe/.` ran, and `./s.sh/.` read s.sh (red team F13, 2026-10-19)
		if (!bare && csPath.Of(name).ForFiles is var given && RunsThroughAFile(Path.IsPathRooted(given) ? given : Path.Join(_env.Cwd, given)))
			return NotFound(name, redirects, "Not a directory", 126);   // joined, not normalized: normalizing drops the `/.`
		// a bare name not on PATH: C#Bash's own folder, System32 and the Windows folder only (so `cmd` runs on an
		// empty PATH), else not found. Windows' launcher searched for it, the current directory included in an
		// ordinary terminal (and under Claude Code through an empty PATH entry): a planted `.exe` ran (2026-10-17)
		if (bare && found is null && (found = FallbackProgram(name)) is null)
			{
			// cygpath: not needed here, and said so (RULED 2026-11-07, "get over it, you don't need cygpath"; the hint was
			// never built until daq-a1's report, 2026-11-12); never to WSL, which has none
			if (name == "cygpath")
				{
				using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;   // once: `2>f` keeps both lines
				Console.Error.WriteLine($"{ErrorPrefix}{name}: command not found");
				Console.Error.WriteLine("cygpath: (C#Bash: none, and none needed: its paths are already Windows-rooted with forward slashes, C:/x; use the path as it is, \"$PWD/x\" for an absolute one, or realpath -m x)");
				return 127;
				}
			// the last step: the tool in WSL (Fallbacks; not a bash builtin C#Bash lacks, which WSL's sh would answer)
			if (!Builtins.NotImplemented(name) && Fallbacks.Wsl is { } wsl)
				{
				int rc = RunInWsl(wsl, name, args, tempAssign, redirects, clearEnv, unsetEnv);
				Unserviced.Log(name, "(not found)", $"{name}: not found, run in WSL", args, rc == 127 ? "not in WSL either, exit 127" : $"ran in WSL, exit {rc}");
				return rc;
				}
			return NotFound(name, redirects);
			}

		// Shebang dispatch: Windows cannot exec a #! script directly. When the command
		// names an actual script file, read its interpreter line and run it ourselves —
		// in-process when it's bash/sh (we are the shell), spawning otherwise. A bare name is a
		// script at its PATH match only, never in the current directory, as bash: a planted #! `git`
		// there ran instead of git.exe, and a script found on PATH said "Permission denied"
		// (2026-10-17). A PATHEXT match is a program: never opened for its first line.
		var script = bare ? (found is not null && !IsProgramFile(found) ? found : null) : name;
		bool binary = false;
		if (script is not null && TryResolveScriptFile(script, !bare, out var scriptPath, out var shebang, out binary))
			{
			var (interp, interpArgs) = ResolveInterpreter(shebang);
			var ib = Path.GetFileNameWithoutExtension(interp).ToLowerInvariant();
			if (ib is "bash" or "sh" or "")
				{
				// in-process, so it takes its redirects and `VAR=x` the way a builtin does. Both were
				// dropped: `./s.sh > out` printed to the terminal, `FOO=1 ./s.sh` saw no FOO (2026-10-04)
				using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
				using var temp  = ApplyTempAssignments(tempAssign);
				return RunScriptInProcess(bare ? csPath.FromNative(found!).Shell : name, scriptPath, args, interpArgs);   // bash's $0: the path it found
				}
			// External interpreter: <interp> [shebang args] <script> <args...>,
			// using the basename so PATH resolves it (Unix interpreter paths won't exist).
			// The chain is capped: `#!/usr/bin/env self` re-entered here until the stack overflowed and
			// the shell died (GNU execs forever; 2026-10-17)
			if (_interpreterDepth >= MaxInterpreterDepth)
				{
				using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
				Console.Error.WriteLine($"{ErrorPrefix}{name}: {shebang}: bad interpreter: too many levels of interpreters");
				return 126;
				}
			// an interpreter that is nowhere: bash's "bad interpreter" (126); through `/usr/bin/env x`, what env says
			// (127). Both were "x: command not found" (red team, 2026-10-17)
			var interpName = Path.GetFileName(interp);
			if (ResolveOnPath(interpName, tempPath) is null && FallbackProgram(interpName) is null)
				{
				var first = shebang.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)[0];
				bool viaEnv = Path.GetFileName(first) == "env";
				using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;
				Console.Error.WriteLine(viaEnv ? $"{first}: '{interpName}': No such file or directory"
				                               : $"{ErrorPrefix}{name}: {first}: bad interpreter: No such file or directory");
				return viaEnv ? 127 : 126;
				}
			var spawn = new List<string>(interpArgs) { scriptPath };
			spawn.AddRange(args);
			_interpreterDepth++;
			try     { return ExecExternal(Path.GetFileName(interp), spawn, tempAssign, redirects, clearEnv, unsetEnv); }
			finally { _interpreterDepth--; }
			}
		if (binary) return NotFound(name, redirects, "cannot execute binary file: Exec format error", 126);   // bash's words

		// a name with a slash is a path from this shell's directory, as bash. Handed over relative, Windows SEARCHED
		// for it (C#Bash's folder, the cwd unless NoDefaultCurrentDirectoryInExePath, PATH): under Claude Code
		// `sub/w.exe` was "command not found", and a `sub/v.exe` under a PATH directory ran from there (2026-10-17)
		var fileName = bare ? (found is null ? name : FromShellCwd(found)) : FromShellCwd(csPath.Of(name).ForFiles);   // a relative PATH entry's match too
		// `>>` and the shell's own redirects hand a child an append-only handle, so concurrent appenders
		// interleave (DECISIONS 2026-10-04). An MSYS program (Git's usr/bin tools) takes that handle as
		// read-only and every write failed (Bad file descriptor): it gets a write handle at the end.
		bool msysChild = ChildLauncher.IsMsysProgram(fileName);
		var appendAccess = msysChild ? ChildLauncher.Access.AppendAtEnd : ChildLauncher.Access.Append;
		// an inherited append-only handle (a nested shell under `>> f`) reopened for an MSYS child, once per handle so a
		// 2>&1 stdout and stderr keep sharing one (2026-10-17)
		var msysReopened = new Dictionary<IntPtr, IntPtr>();
		IntPtr MsysWritable(IntPtr h)
			{
			if (msysReopened.TryGetValue(h, out var w)) return w;
			return msysReopened[h] = ChildLauncher.WritableForMsys(h) is { } reopened ? OneMsysAppend(reopened).DangerousGetHandle() : h;
			}
		// and ONE such handle per file: two (`>> f 2>> f`, or a nested shell's two append handles on f) both started at
		// the end and the second write overwrote the first ("ls: cannot..." lost its first 10 bytes; red team F3,
		// 2026-10-19). One handle appends in the order the child writes.
		var msysAppend = new Dictionary<(uint, ulong), SafeFileHandle>();
		SafeFileHandle OneMsysAppend(SafeFileHandle h)
			{
			if (ChildLauncher.FileId(h.DangerousGetHandle()) is not { } id) return Keep(h);
			if (msysAppend.TryGetValue(id, out var first)) { h.Dispose(); return first; }
			return msysAppend[id] = Keep(h);
			}
		var psi = new ProcessStartInfo
			{
			FileName         = fileName,
			UseShellExecute  = false,
			WorkingDirectory = _launchDir ?? _env.Cwd,   // this shell's own cwd (a pipeline stage's may differ from the process's); RunInWsl's System32
			};

		// the child's own path shape, picked once (csPath.TargetOf): a Windows program gets the MSYS-form paths in an
		// argument in Windows form, as under Git Bash; wsl.exe's command gets them in Linux form; an MSYS program reads them
		// itself. Off with MSYS_NO_PATHCONV, or MSYS2_ARG_CONV_EXCL (`*`, or `;`-separated prefixes), as in Git Bash.
		var pathTarget = csPath.TargetOf(fileName, msysChild, args);
		string Setting(string n) => tempAssign.FindLast(t => t.Item1 == n) is { Item1: not null } a ? a.Item2 : _env.Get(n);
		var excl = Setting("MSYS2_ARG_CONV_EXCL");
		bool convert = pathTarget != PathTarget.Msys && Setting("MSYS_NO_PATHCONV").Length == 0 && excl != "*";
		var excluded = excl.Length > 0 ? excl.Split(';') : null;
		// this shell run again reads /c/x itself, as an MSYS program does, so it gets its arguments as typed: Git Bash's
		// nested bash gets `/c/x` (`bash -c 'echo $1' _ /c/x` printed C:/x here until 2026-11-07). Looked up only when an
		// argument would change.
		bool? self = null;
		foreach (var arg in args)
			{
			var a = convert ? csPath.InArgument(arg, pathTarget, excluded) : arg;
			if (a != arg && (self ??= ChildLauncher.IsThisShell(fileName))) a = arg;
			psi.ArgumentList.Add(a);
			}

		// a child's environment is the shell's exported variables and nothing else, as bash: it began as C#Bash's own
		// process environment, so `unset X` and `export -n X` (PATH included) never reached a child, and an exported
		// `path` replaced PATH (Windows names are case-blind) (red team, 2026-10-17). Every variable inherited at
		// startup is imported exported, so nothing the shell has is lost.
		psi.Environment.Clear();
		if (!clearEnv)
			{
			foreach (var (k, v) in _env.GetExportedVars())
				psi.Environment[k] = v;
			if (_env.IsExported("PATH"))
				{
				foreach (var k in psi.Environment.Keys.Where(k => k != "PATH" && k.Equals("PATH", StringComparison.OrdinalIgnoreCase)).ToList())
					psi.Environment.Remove(k);
				psi.Environment["PATH"] = csPath.WindowsList(_env.Get("PATH"));   // the exit form, `C:/x;F:/y`
				}
			}
		if (!clearEnv)
			foreach (var (k, v) in ExportedFunctionVars()) psi.Environment[k] = v;
		// env -u NAME (2026-10-08), before env's assignments, as GNU env: `env -u X X=1 prog` gives prog X=1 (the
		// removal came last until 2026-11-11, so X arrived unset; git-b3's report)
		if (unsetEnv is not null)
			foreach (var u in unsetEnv) psi.Environment.Remove(u);
		// `PATH=... cmd` too: a Windows-form PATH given for a child reaches it entry for entry, slashes forward
		foreach (var (k, v) in tempAssign)
			psi.Environment[k] = k == "PATH" ? csPath.WindowsList(v) : v;
		// nor in a child's: a program C#Bash starts would take an empty PATH entry as its cwd too (2026-10-17)
		if (psi.Environment.TryGetValue("PATH", out var childPath) && childPath is not null)
			psi.Environment["PATH"] = csPath.WithoutEmptyEntries(childPath);
		// a Windows program's environment as Git Bash hands it over: each value converted as an argument would be
		// (csPath.InValue). `P=/e/x prog` gave a .NET program `/e/x`, which it read as C:/e/x (guy-e3,
		// 2026-11-07; the architect's "yes"). Not PATH (its exit form, above), not an exported function; not for an MSYS
		// program or this shell itself, which read /c/x themselves (Git Bash's nested bash sees /c/x). Off with
		// MSYS_NO_PATHCONV; MSYS2_ARG_CONV_EXCL does not touch it (Git Bash converts under `*`, measured); MSYS2_ENV_CONV_EXCL
		// is `*` or `;`-separated prefixes of NAME=value, case-sensitive, as Git Bash.
		var envExcl = Setting("MSYS2_ENV_CONV_EXCL");
		if (pathTarget != PathTarget.Msys && Setting("MSYS_NO_PATHCONV").Length == 0 && envExcl != "*")
			{
			var envExcluded = envExcl.Length > 0 ? envExcl.Split(';', StringSplitOptions.RemoveEmptyEntries) : null;
			foreach (var k in psi.Environment.Keys.ToList())
				{
				if (k.Equals("PATH", StringComparison.OrdinalIgnoreCase) || k.StartsWith("BASH_FUNC_", StringComparison.Ordinal)
				    || psi.Environment[k] is not { Length: >= 2 } v) continue;
				var nv = csPath.InValue(v, pathTarget);
				if (nv == v) continue;
				if (envExcluded is not null && Array.Exists(envExcluded, p => (k + "=" + v).StartsWith(p, StringComparison.Ordinal))) continue;
				self ??= ChildLauncher.IsThisShell(fileName);   // looked up only when a value would change
				if (self.Value) break;
				psi.Environment[k] = nv;
				}
			}
		// ONE temp folder for every C#Bash (the architect, 2026-11-24): this shell run again gets this one's in TMP, TEMP and
		// TMPDIR, whatever was typed for it (`env -i`, `env -u` too): `TMP=/tmp/x TEMP=/tmp/y bash` gave the child the
		// user's temp folder as /tmp, not its parent's (bugs list 6). Any other program gets what was typed for it.
		// (looked up only when a value differs: nothing typed, and the three are already the place)
		var tempPlace = csPath.FromNative(ShellEnvironment.TempFolder).Shell;
		bool tempDiffers = false;
		foreach (var tempVar in (ReadOnlySpan<string>)["TMP", "TEMP", "TMPDIR"])
			tempDiffers |= !psi.Environment.TryGetValue(tempVar, out var tv) || tv != tempPlace;
		if (tempDiffers && (self ??= ChildLauncher.IsThisShell(fileName)))
			{
			foreach (var tempVar in (ReadOnlySpan<string>)["TMP", "TEMP", "TMPDIR"])
				{
				foreach (var k in psi.Environment.Keys.Where(k => k != tempVar && k.Equals(tempVar, StringComparison.OrdinalIgnoreCase)).ToList())
					psi.Environment.Remove(k);
				psi.Environment[tempVar] = tempPlace;
				}
			}

		// ── the child's std handles (DECISIONS 2026-10-04: the real file handle) ─────────────
		// Each of fd 0-2 starts where this shell's own stream points NOW -- the newest installation
		// wins: a `$( )` or `{ } > f` inside a pipeline stage used to lose to the stage's pipe, so
		// `echo "$(ext)" | cat` captured nothing (found 2026-10-04). The writers are taken HERE: the
		// console slots are per thread, and on a pump thread `Console.Error` is the real stderr.
		// The redirects then apply
		// LEFT TO RIGHT as bash's dup2 applies them: `2>&1 >f` leaves stderr on the OLD stdout. A file
		// or /dev/null is a handle the child holds itself, so it outlives the shell and another
		// command can read it meanwhile. Only an in-process end -- a pipeline stage, a `$( )` capture,
		// an in-process `{ } > f`, a here-doc, an `exec 3>` stream -- needs a pipe and a pump here.
		var opened    = new List<SafeFileHandle>();   // files and NUL opened here; closed once the child holds its own
		var handedOff = new List<FileStream>();       // the shell's own redirect files the child writes too
		SafeFileHandle? nul = null;
		SafeFileHandle Nul() => nul ??= Keep(ChildLauncher.Open("NUL", ChildLauncher.Access.Null));
		SafeFileHandle Keep(SafeFileHandle h) { opened.Add(h); return h; }

		// The shell's own file redirect (`nohup cmd > log`: the redirect belongs to the builtin;
		// `{ ext; } > f`; `exec 3>f`) is handed to the child as its OWN append handle to that file, not
		// pumped: `nohup server > log 2>&1 &` must outlive the shell. The shell flushes first and moves
		// to the end after the child, so `{ echo a; ext; echo b; } > f` keeps a, ext, b in order.
		ChildFd? HandOff(FileStream fs, TextWriter? text)
			{
			try
				{
				text?.Flush(); fs.Flush();
				var opened1 = ChildLauncher.Open(ShellFile.PathOf(fs), appendAccess);
				var h = msysChild ? OneMsysAppend(opened1) : Keep(opened1);
				handedOff.Add(fs);
				return new HandleFd(h);
				}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ObjectDisposedException)
				{ return null; }   // keep the pump
			}
		// Where an in-process writer leads, for a child. Judged by the WRITER, not ConsoleMux.Raw: `1>&2`
		// and `>/dev/stderr` swap the writer and leave Raw on an outer file.
		ChildFd Destination(TextWriter text, Stream? raw)
			{
			if (ReferenceEquals(text, TextWriter.Null)) return new HandleFd(Nul());   // in-process > /dev/null
			if (text is BadDescriptorWriter) return new HandleFd(Nul());              // a closed stdout: NUL, as `ext >&-`
			var sw = text as StreamWriter;
			if (sw?.BaseStream is FileStream fs && HandOff(fs, sw) is { } f) return f;
			if (sw is not null && raw is not null && !ConsoleMux.Capturing && ReferenceEquals(sw.BaseStream, raw))
				return new OutPumpFd(raw, null, ReferenceEquals(raw, ConsoleMux.PipeOut));   // bytes: a pipeline stage
			return new OutPumpFd(null, text, false);                                       // text: a `$( )` capture
			}

		var fds = new ChildFd[3];
		// fd 0's default is taken only if no redirect replaces it: taking it hands over what a `read`
		// buffered, so `while read; do ext < /dev/null; done < f` lost the loop's input (2026-10-10)
		// An in-process `< /dev/null` (a group's, a builtin's, `eval`'s) or a closed stdin: NUL, as Destination does for
		// stdout and as the 2026-10-04 rule says (`/dev/null` is the NUL device for every external child). It was a pumped
		// empty stream, which the refusal protocol counts as input it cannot give again, so a refused program was neither
		// marked nor run again under Claude Code's `eval '...' < /dev/null` (bug (1), DECISIONS 2026-11-22).
		ChildFd Stdin() => fds[0] ??= ReferenceEquals(ConsoleMux.RawIn, Stream.Null) || ConsoleMux.In is BadDescriptorReader
			? new HandleFd(Nul()) : CurrentStdin();
		fds[1] = ConsoleMux.OutSwapped ? Destination(ConsoleMux.Out, ConsoleMux.Raw) : new InheritFd(1);
		fds[2] = !ConsoleMux.ErrSwapped ? new InheritFd(2)
		       : ReferenceEquals(ConsoleMux.Err, ConsoleMux.Out) ? fds[1]   // in-process 2>&1, or `|&`: one destination, one pipe
		       : Destination(ConsoleMux.Err, null);

		ChildFd OpenTarget(string raw, string target, ChildLauncher.Access how)
			{
			try
				{
				var h = ChildLauncher.Open(target, how);
				return new HandleFd(how == ChildLauncher.Access.AppendAtEnd ? OneMsysAppend(h) : Keep(h));
				}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
				{ throw new RedirectException($"{raw}: {RedirectMessage(target, ex, how != ChildLauncher.Access.Read)}"); }
			}
		// A here-document for a child: through a pipe up to 65,536 UTF-8 bytes, beyond that a temporary file, as bash 5.1
		// hands them over (bugs list 16, 2026-11-27: always a pipe, so `[ -f /dev/stdin ]` in the child was false). The
		// file is deleted when the last handle to it, the child's, closes. A handle, not a FileStream: its finalizer could
		// close the handle before the child starts. The UTF-8 count runs only where the length leaves it open.
		ChildFd HereFd(string text)
			{
			if (text.Length * 3L <= 65536 || (text.Length <= 65536 && ShellEncoding.Utf8.GetByteCount(text) <= 65536))
				return new InPumpFd(null, null, text);
			var path = Path.Combine(Path.GetTempPath(), $"bash-heredoc-{Environment.ProcessId}-{Guid.NewGuid():N}.tmp");
			var h = Keep(File.OpenHandle(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read | FileShare.Delete, FileOptions.DeleteOnClose));
			System.IO.RandomAccess.Write(h, ShellEncoding.Utf8.GetBytes(text), 0);
			ChildLauncher.SeekHandle(h, 0);   // the child reads from the shared OS file pointer
			return new HandleFd(h);
			}
		// /dev/tty: the console itself; with none, bash's "No such device or address"
		ChildFd ConsoleTarget(string device, string raw)
			{
			try { return new HandleFd(Keep(ShellFile.OpenTty(device, ChildLauncher.Access.Device))); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
				{ throw new RedirectException($"{raw}: No such device or address"); }
			}
		ChildFd OutputTarget(string raw, string target, bool append, bool clobber)
			{
			if (raw == "/dev/null")   return new HandleFd(Nul());
			if (raw == "/dev/stdout") return fds[1];
			if (raw == "/dev/stderr") return fds[2];
			if (raw == "/dev/tty")    return ConsoleTarget("CONOUT$", raw);
			if (Options.NoClobber && !append && !clobber && File.Exists(target))
				throw new RedirectException($"{raw}: cannot overwrite existing file");
			return OpenTarget(raw, target, append ? appendAccess : ChildLauncher.Access.Truncate);
			}

		// what this command's own redirects made of stdin, for a later `> /dev/stdin` in the same command (`cmd < f >
		// /dev/stdin` writes f, as GNU applies them in order; the shell's stdin is what an earlier one did not replace)
		bool stdinSet = false; string? stdinWrite = null;
		try
			{
			foreach (var r in redirects)
				{
				if (r.Kind is RedirectKind.Heredoc or RedirectKind.HeredocStrip)
					{ fds[0] = HereFd(HereBody(r)); stdinSet = true; stdinWrite = FileTests.StdinIsPipe; continue; }
				if (r.Kind == RedirectKind.HereString)
					{ fds[0] = HereFd(HereBody(r) + "\n"); stdinSet = true; stdinWrite = FileTests.StdinIsPipe; continue; }

				var raw    = ExpandRedirectWord(r.Target);
				var target = csPath.Of(raw).ForFiles;
				int fd     = r.Fd ?? (r.Kind is RedirectKind.Input or RedirectKind.InputDup or RedirectKind.ReadWrite ? 0 : 1);
				var kind   = DeviceRedirect(r.Kind, ref raw, ref target, stdinSet, stdinWrite);   // /dev/zero, /dev/fd/N, ... as what they amount to
				if (kind is null) continue;                      // `< /dev/stdin`
				switch (kind)
					{
					case RedirectKind.Input:
					case RedirectKind.ReadWrite:
						{
						var t = raw == "/dev/null" ? new HandleFd(Nul())
						      : ShellFile.Device(raw) is "zero" or "random" ? new InPumpFd(ShellFile.OpenInput(raw), null, null)   // fed until the child stops reading
						      : raw == "/dev/tty" ? ConsoleTarget("CONIN$", raw)
						      : OpenTarget(raw, target, r.Kind == RedirectKind.ReadWrite ? ChildLauncher.Access.ReadWrite : ChildLauncher.Access.Read);
						if (fd <= 2) fds[fd] = t;   // a Windows child has fds 0-2 only
						if (fd == 0)
							{
							stdinSet = true;
							stdinWrite = raw is "/dev/null" or "/dev/tty" ? raw : ShellFile.Device(raw) is null ? target : null;
							}
						break;
						}
					case RedirectKind.OutputBoth:
					case RedirectKind.AppendBoth:
						fds[1] = OutputTarget(raw, target, r.Kind == RedirectKind.AppendBoth, clobber: false);
						fds[2] = fds[1];
						break;
					case RedirectKind.Output:
					case RedirectKind.Clobber:
					case RedirectKind.Append:
						{
						var t = OutputTarget(raw, target, r.Kind == RedirectKind.Append, r.Kind == RedirectKind.Clobber);
						if (fd <= 2) fds[fd] = t;   // `3>f` still creates f, as in bash
						break;
						}
					case RedirectKind.OutputDup:
					case RedirectKind.InputDup:
						{
						if (fd > 2) break;
						// the target of a dup is an fd number or "-": test the RAW word (see ApplyRedirects)
						if (raw == "-") { fds[fd] = new HandleFd(Nul()); break; }   // n>&- closes n; NUL is the nearest a Windows child has
						if (!int.TryParse(raw, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int src)) throw new RedirectException($"{raw}: ambiguous redirect");
						if (src <= 2) { fds[fd] = src == 0 ? Stdin() : fds[src]; break; }
						if (!_fds.TryGetValue(src, out var s) || s is null) throw new RedirectException($"{src}: Bad file descriptor");
						var piped = LfReader.Release(s);   // a file: from where `read -u` stopped; a pipe: on through its reader
						fds[fd] = fd == 0 ? (piped is not null ? new InPumpFd(null, piped, null) : new InPumpFd(s, null, null))
						        : (s is FileStream sfs ? HandOff(sfs, null) : null) ?? new OutPumpFd(s, null, false);
						break;
						}
					}
				}
			}
		catch (RedirectException ex)
			{
			// reported where this command's stderr points by then, as bash does in the child after
			// fork (so `cmd 2>/dev/null >/no/dir/f` is silent), and the command does not run
			ReportTo(fds[2], $"{ex.Prefix ?? ErrorPrefix}{ex.Message}");
			foreach (var h in opened) h.Dispose();
			return 1;
			}

		Stdin();   // no redirect replaced fd 0

		// one pipe per distinct in-process end: `2>&1` into a capture is ONE pipe, so the order holds
		var pipes = new Dictionary<ChildFd, (SafeFileHandle Shell, SafeFileHandle Child)>();
		IntPtr HandleFor(ChildFd f) => f switch
			{
			InheritFd i => i.Fd > 0 && msysChild ? MsysWritable(ChildLauncher.StdHandle(i.Fd)) : ChildLauncher.StdHandle(i.Fd),
			HandleFd h  => h.Handle.DangerousGetHandle(),
			SharedFileFd s => s.Handle.DangerousGetHandle(),
			_           => (pipes.TryGetValue(f, out var p) ? p : pipes[f] = ChildLauncher.Pipe(childReads: f is InPumpFd)).Child.DangerousGetHandle(),
			};

		Process proc;
		bool hideConsole = HiddenConsole.NeedsHiding;   // console-less shell: no window per child
		// A child that outlives the shell leaves any C#Bash job above us (a nested shell), and gets a
		// hidden console of its OWN unless ours is a real terminal: a hidden console's host dies with
		// the job of the shell that made it (DECISIONS 2026-10-05).
		bool detached   = ChildOutlivesShell;
		bool ownConsole = detached && HiddenConsole.ConsoleMayDieWithAShell;
		// the refusal protocol's mark: only where a 127 is run again (a bare name's program in ~/.bash/bin, its stdin
		// replayable); without it a program called by path would refuse in silence, with nothing to run it again. An
		// inherited or exported one is removed; one written on the command itself (`BASH_RERUN_ON_127=1 prog`, `env
		// BASH_RERUN_ON_127=1 prog`) is the caller's own and goes through as written, over C#Bash's (RULED 2026-11-17, the
		// architect: "Your position, go"; git-9d: a program's tests against the protocol call it by path)
		string? written = null;
		foreach (var (k, v) in tempAssign) if (k == RerunMark) written = v;
		psi.Environment.Remove(RerunMark);
		if (written is not null) psi.Environment[RerunMark] = written;
		else if (bare && program is null && Reruns(fileName) && fds[0] is not InPumpFd { GiveBack: null, Literal: null })
			psi.Environment[RerunMark] = "1";
		try
			{
			if (Timing.On) Timing.Mark("ext+ " + name);   // the performance review's timing switch
			Builtins.FlushBuffered();   // nothing the shell buffered may come after the child's output (2026-10-28)
			proc = ChildLauncher.Start(psi, HandleFor(fds[0]), HandleFor(fds[1]), HandleFor(fds[2]),
			                           noWindow: hideConsole || ownConsole, breakaway: detached, newGroup: _currentJob?.NewProcessGroup == true);
			// the refusal protocol: which program ran, and whether its stdin could be given to another (ExecExternal)
			t_ranProgram = bare ? fileName : null;
			t_ranUnreplayable = fds[0] is InPumpFd { GiveBack: null, Literal: null };
			}
		catch (System.ComponentModel.Win32Exception ex)
			{
			// bash-style diagnostics, routed to wherever this command's stderr was sent
			// (so `cmd 2>/dev/null` really is silent)
			// a refusal names the path found on PATH, as bash ("/x/p1/tool: Permission denied"); a path name that is a
			// directory, or goes through a file, says what bash's exec says, 126 (it was "Permission denied" and 127
			// "No such file or directory", 2026-10-17)
			string? notRunnable = bare ? null : Directory.Exists(fileName) ? "Is a directory" : RunsThroughAFile(fileName) ? "Not a directory" : null;
			// Windows starts no program whose working directory is over MAX_PATH (error 267, "The directory name is
			// invalid"), though the shell itself can be there (longPathAware, 2026-10-17): say so, 126
			// (the directory, its trailing `\` and the NUL in 260: over 258 characters). The test was `>= 260`, so at exactly
			// 259 Windows' own text came out with 127, "command not found" to a script (red team F10, 2026-10-19); error 267
			// while the shell's directory exists can only be the length
			if (ex.NativeErrorCode == 267 && Directory.Exists(_env.Cwd)) notRunnable = "cannot start a program in a directory over 258 characters (a Windows limit)";
			// nor one whose own path is (error 206, "The filename or extension is too long"; cmd cannot either)
			// Error 206 is also a command line over 32767 characters: bash's E2BIG, "Argument list too long". It named the
			// path for both (2026-10-30: a big `xargs` batch said "path is over 260 characters")
			if (ex.NativeErrorCode == 206)
				notRunnable = fileName.Length >= 260 ? "cannot start a program whose path is over 260 characters (a Windows limit)" : "Argument list too long";
			// a refusal of ChildLauncher's own (a batch file's argument it cannot pass safely): its message, 126
			if (ex.NativeErrorCode == ChildLauncher.ErrorBadArguments) notRunnable = ex.Message;
			bool denied = notRunnable is not null || ex.NativeErrorCode is 5 or 193;
			ReportTo(fds[2], notRunnable is not null ? $"{ErrorPrefix}{name}: {notRunnable}"
			                 : ex.NativeErrorCode is 2 or 3 ? $"{ErrorPrefix}{name}: {(bare ? "command not found" : "No such file or directory")}"
			                 : denied ? $"{ErrorPrefix}{(found is not null ? csPath.FromNative(found).Shell : name)}: Permission denied"
			                 : $"{ErrorPrefix}{name}: {ex.Message}");
			foreach (var p in pipes.Values) { p.Shell.Dispose(); p.Child.Dispose(); }
			foreach (var h in opened) h.Dispose();
			return denied ? 126 : 127;
			}
		finally
			{
			// the child holds its own pipe ends: EOF reaches us when it exits. A give-back pipe's read end is kept, to
			// read back what the child leaves in it
			foreach (var (end, p) in pipes)
				if (end is not InPumpFd { GiveBack: not null }) p.Child.Dispose();
			}

		Builtins.TakeSignal(proc.Id);   // an earlier process of this id
		if (_currentJob is not null) _currentJob.ChildPid = proc.Id;
		if (!detached) ChildJobs.Attach(proc, _env.Limits);   // dies with us (host timeout kills), under `ulimit`'s limits - best effort
		else ChildJobs.AttachDetached(proc, _env.Limits);      // outlives us, still under them (2026-12-03)
		if (hideConsole && !detached) HiddenConsole.Adopt(proc);   // never share a detached child's console

		bool brokenPipe = false;
		var pumps = new List<Thread>(2);
		GiveBackFeed? giveBack = null;   // the stdin give-back (2026-11-05)
		try
			{
			foreach (var (end, pipe) in pipes)
				{
				var shellEnd = new FileStream(pipe.Shell, end is InPumpFd ? FileAccess.Write : FileAccess.Read, 4096, false);
				if (end is InPumpFd { GiveBack: not null } gb)
					{
					var g = giveBack = new GiveBackFeed { ReadEnd = pipe.Child };
					g.Feeder = new Thread(() => FeedChildGivingBack(gb, shellEnd, g)) { IsBackground = true };
					g.Feeder.Start();
					continue;
					}
				Thread t = end switch
					{
					InPumpFd i  => new Thread(() => FeedChild(i, shellEnd)),
					OutPumpFd o => new Thread(() => { if (DrainChild(o, shellEnd)) { brokenPipe = true; try { Builtins.KillTree(proc); } catch { } } }),   // never the adopted console's host
					_           => throw new InvalidOperationException(),
					};
				t.IsBackground = true;
				t.Start();
				if (end is OutPumpFd) pumps.Add(t);   // a feeder may block on a child that stopped reading: not joined
				}

			proc.WaitForExit();
			if (Timing.On) Timing.Mark("ext- " + name);
			foreach (var t in pumps) t.Join();
			if (giveBack is { } gbf && fds[0] is InPumpFd { GiveBack: { } stagePipe })
				{
				// What the child did not read goes back to the stage's pipe, as a shared OS pipe leaves it (bash, Git Bash).
				// Stop the feeder (a read blocked on the stage's pipe wakes); a write blocked on the full OS pipe is freed by
				// reading the pipe back; then the rest of it, and what the feeder held: in that order.
				gbf.Stop.Cancel();
				var back = new MemoryStream();
				ChildLauncher.ReadAvailable(gbf.ReadEnd!, back);
				if (gbf.Feeder!.Join(10000))
					{
					ChildLauncher.ReadAvailable(gbf.ReadEnd!, back);
					if (gbf.InHand is { Length: > 0 } held) back.Write(held, 0, held.Length);
					stagePipe.Unread(back.ToArray());
					}
				gbf.ReadEnd!.Dispose();
				}
			if (fds[0] is SharedFileFd read && ChildLauncher.HandlePosition(read.Handle) is >= 0 and var at)
				try { read.File.Position = at; } catch (IOException) { }   // the shell reads on from where the child stopped
			foreach (var fs in handedOff) { try { fs.Seek(0, SeekOrigin.End); } catch { } }   // after what the child wrote
			AddChildCpu(proc);   // for `time`'s user/sys
			int code = proc.ExitCode, signaled = Builtins.TakeSignal(proc.Id);
			if (signaled > 0 && code == -1) return 128 + signaled;   // `kill` ended it (-1 is Process.Kill's), not it itself
			return brokenPipe ? 141 : ShellStatus(code);
			}
		finally
			{
			if (_currentJob is not null) _currentJob.ChildPid = 0;
			// The files are closed only now, after the child: the last close of a file it rewrote,
			// done by the child's exit, cost +0.65 ms a launch (measured, AOT, best of 21).
			foreach (var h in opened) h.Dispose();
			}
		}

	// ── a child's std handle: where it points ───────────────────────────────────────────
	private abstract record ChildFd;
	/// <summary>This shell's own std handle (0, 1 or 2), passed straight to the child.</summary>
	private sealed record InheritFd(int Fd) : ChildFd;
	/// <summary>A file or NUL opened for this command.</summary>
	private sealed record HandleFd(SafeFileHandle Handle) : ChildFd;
	/// <summary>A file this shell reads, given to the child itself (CurrentStdin).</summary>
	private sealed record SharedFileFd(FileStream File, SafeFileHandle Handle) : ChildFd;
	/// <summary>An in-process destination: bytes into <c>Raw</c> (a pipeline stage when
	/// <c>PipeStage</c>: a closed reader is SIGPIPE), else text into <c>Text</c>.</summary>
	private sealed record OutPumpFd(Stream? Raw, TextWriter? Text, bool PipeStage) : ChildFd;
	/// <summary>An in-process source: bytes from <c>Raw</c>, text from <c>Text</c>, or a literal (a here-doc).</summary>
	private sealed record InPumpFd(Stream? Raw, TextReader? Text, string? Literal, PipeBuffer? GiveBack = null, byte[]? Prefix = null) : ChildFd;   // GiveBack, Prefix: the stdin give-back

	// The stdin give-back (2026-11-05; the 2026-11-01 spike): a pipeline stage's pipe fed to a native child, and what comes back after it.
	// It was CopyTo to the end and never joined: what the child did not read was lost (koliada-net-73's `grep -f <(hg)`), and the
	// feeder went on taking input meant for the next command (the 2026-10-10 loop limitation).
	private sealed class GiveBackFeed
		{
		public readonly CancellationTokenSource Stop = new();
		public byte[]? InHand;   // read from the stage's pipe, not yet written to the child's
		public Thread? Feeder;
		public SafeFileHandle? ReadEnd;   // the shell's own read end of the child's stdin pipe
		}

	/// <summary>The prefix (what a read before us had buffered), then the stage's pipe a read at a time, into the
	/// child's stdin; stops as soon as it is told, holding nothing back: what it read and could not write is InHand.</summary>
	private static void FeedChildGivingBack(InPumpFd src, FileStream toChild, GiveBackFeed g)
		{
		try
			{
			if (src.Prefix is { Length: > 0 } pre) { g.InHand = pre; toChild.Write(pre, 0, pre.Length); toChild.Flush(); g.InHand = null; }
			var buf = new byte[4096];
			while (true)
				{
				int n = src.GiveBack!.Read(buf, 0, buf.Length, g.Stop.Token);
				if (n <= 0) break;   // 0: the stage's input ended; -1: told to stop
				g.InHand = buf[..n];
				toChild.Write(buf, 0, n);
				toChild.Flush();
				g.InHand = null;
				}
			}
		catch { }
		try { toChild.Dispose(); } catch { }
		}

	/// <summary>The child's stdin by default: a pipeline stage's pipe, an in-process `&lt; file` or
	/// here-doc, or this process's own stdin -- with whatever a `read` before us buffered and did
	/// not consume first. That used to be lost: `printf 'a\nb\n' | { read x; ext; }` gave ext nothing.</summary>
	/// <remarks>A FILE the shell reads goes to the child itself, at the offset the shell has used up to
	/// (what a `read` buffered ahead is given back): the child reads what it reads, and the shell goes
	/// on from where the child stopped, as a Unix child shares the file offset. A `< file` on the
	/// loop, or the shell's own stdin being a file (`bash script < list`), used to be pumped WHOLE into
	/// the child, so `while read -r f; do ext; done < list` ended after one line (found 2026-10-10).
	/// Only a pipe, a here-doc or a text source is still pumped.</remarks>
	private static ChildFd CurrentStdin()
		{
		var lf = ConsoleMux.In as LfReader;
		var pending = lf?.TakeBuffered();
		int pendingBytes = pending is { Length: > 0 } ? ShellEncoding.Utf8.GetByteCount(pending) : 0;
		if (ConsoleMux.RawIn is FileStream file && file.CanSeek)
			{
			// the handle is taken ONCE, here: .NET's getter puts the OS pointer (what the child reads from) at
			// the stream's position, so a second call after the child would undo what the child read
			try { file.Position -= pendingBytes; return new SharedFileFd(file, file.SafeFileHandle); }
			catch (IOException) { }   // not where it can rewind: pumped, as before
			}
		if (!ConsoleMux.InSwapped && ConsoleMux.RawIn is null && Console.IsInputRedirected
		    && ChildLauncher.StdHandle(0) is var std && ChildLauncher.IsDiskFile(std))
			{
			using var h = new SafeFileHandle(std, ownsHandle: false);
			if (pendingBytes == 0 || ChildLauncher.SeekHandle(h, -pendingBytes, fromCurrent: true)) return new InheritFd(0);
			}
		Stream Prefixed(Stream raw) => pending is { Length: > 0 } ? new PrefixedStream(ShellEncoding.Utf8.GetBytes(pending), raw) : raw;
		// a pipeline stage's pipe is fed so that what the child does not read comes back (the stdin give-back)
		if (ConsoleMux.RawIn is { } pr && PipeBuffer.Of(pr) is { } pb)
			return new InPumpFd(null, null, null, pb, pending is { Length: > 0 } ? ShellEncoding.Utf8.GetBytes(pending) : null);
		if (ConsoleMux.RawIn is { } raw) return new InPumpFd(Prefixed(raw), null, null);
		// a here-document: its rest as a C#Bash pipe, fed with the give-back, so what the child leaves is read next (bugs list 18)
		if (ConsoleMux.In is HereDocReader hd)
			{
			var pipe = hd.AsPipe();
			return new InPumpFd(null, null, null, pipe, hd.TakeBuffered() is { Length: > 0 } b ? ShellEncoding.Utf8.GetBytes(b) : null);
			}
		if (ConsoleMux.InSwapped)        return new InPumpFd(null, ConsoleMux.In, null);   // a text source
		if (pending is { Length: > 0 })  return new InPumpFd(Prefixed(Console.OpenStandardInput()), null, null);
		return new InheritFd(0);
		}


	/// <summary>Write a diagnostic line to where a child's fd points (the child never ran).</summary>
	private static void ReportTo(ChildFd f, string line)
		{
		try
			{
			switch (f)
				{
				case InheritFd { Fd: 1 }: Console.Out.WriteLine(line); break;
				case InheritFd:           Console.Error.WriteLine(line); break;
				case HandleFd h:          ChildLauncher.Write(h.Handle, ShellEncoding.Utf8.GetBytes(line + "\n")); break;
				case OutPumpFd { Raw: { } raw }: { var b = ShellEncoding.Utf8.GetBytes(line + "\n"); raw.Write(b, 0, b.Length); raw.Flush(); break; }
				case OutPumpFd { Text: { } text }: lock (text) { text.WriteLine(line); text.Flush(); } break;
				}
			}
		catch { }
		}

	/// <summary>Copy an in-process source into the child's stdin, then close it (EOF).</summary>
	private static void FeedChild(InPumpFd src, FileStream toChild)
		{
		try
			{
			if (src.Literal is not null)
				{
				var bytes = ShellEncoding.Utf8.GetBytes(src.Literal);
				toChild.Write(bytes, 0, bytes.Length);
				}
			else if (src.Raw is not null) src.Raw.CopyTo(toChild);
			else if (src.Text is not null)
				{
				using var w = new StreamWriter(toChild, ShellEncoding.Utf8, 4096, leaveOpen: true);
				var buf = new char[4096];
				int n;
				while ((n = src.Text.Read(buf, 0, buf.Length)) > 0) { w.Write(buf, 0, n); w.Flush(); }
				}
			}
		catch { }   // the child stopped reading
		try { toChild.Dispose(); } catch { }
		}

	/// <summary>Copy the child's output into an in-process destination until EOF. Returns true when
	/// the destination is a pipeline stage whose reader has gone (SIGPIPE).</summary>
	private static bool DrainChild(OutPumpFd dest, FileStream fromChild)
		{
		try
			{
			if (dest.Raw is not null)
				{
				var buf = new byte[8192];
				int n;
				while ((n = fromChild.Read(buf, 0, buf.Length)) > 0) dest.Raw.Write(buf, 0, n);
				dest.Raw.Flush();
				}
			else if (dest.Text is not null)
				{
				// byte-transparent text: the shell's own encoding (DECISIONS 2026-10-03)
				using var r = new StreamReader(fromChild, ShellEncoding.Utf8, false, 4096, leaveOpen: true);
				var buf = new char[4096];
				int n;
				while ((n = r.Read(buf, 0, buf.Length)) > 0)
					lock (dest.Text) { dest.Text.Write(buf, 0, n); dest.Text.Flush(); }
				}
			}
		catch (BrokenPipeException) when (dest.PipeStage) { return true; }
		catch { }
		finally { try { fromChild.Dispose(); } catch { } }
		return false;
		}

	// ── redirects ─────────────────────────────────────────────────────────────

	/// <summary>bash wording for a redirect that could not be opened: a directory target reports
	/// "Is a directory" rather than the platform permission error it actually raises.</summary>
	/// <summary>A redirection's word, expanded as bash expands it: braces, pathname expansion and splitting too, and
	/// anything but exactly one word is "WORD: ambiguous redirect", the word as written. It was expanded to one string,
	/// so `read l < *.sdk` opened a file named "*.sdk" (2026-10-30). A plain word keeps the one-string path.</summary>
	private string ExpandRedirectWord(Word w)
		{
		if (w.IsPlainLiteral) return _expander.ExpandToString(w);
		var fields = _expander.ExpandToFields(w);
		return fields.Count == 1 ? fields[0] : throw new RedirectException($"{w.Raw ?? _expander.ExpandToString(w)}: ambiguous redirect");
		}

	private static string RedirectMessage(string target, Exception ex, bool write = false)
		{
		// a pattern that matched nothing is the word itself, which Windows cannot create (GNU would make the file)
		if (write && ex.HResult == Builtins.ErrorInvalidName) return "Invalid argument";
		try { if (Directory.Exists(target)) return "Is a directory"; } catch { }
		if (ex is DirectoryNotFoundException && ShellFile.ThroughAFile(target)) return "Not a directory";   // a child's own redirect
		return Builtins.IoError(ex);
		}

	/// <summary>A redirect of this command failed: report it NOW, on the stderr in effect with this
	/// command's earlier redirects still applied (so `cmd 2>/dev/null >/bad` is silent, as in bash),
	/// then undo them. Execute fails just this command with status 1 and the script carries on;
	/// an unhandled throw used to abandon the whole statement, e.g. the rest of a `{ }` group.</summary>
	private static RedirectException RedirectFailed(RedirectScope scope, string message)
		{
		try { Console.Error.WriteLine($"{CurrentErrorPrefix}{message}"); } catch { }
		scope.Dispose();
		return new RedirectException(message, reported: true);
		}

	/// <summary>A Windows exit code as a shell status (0-255), as bash on Linux would report the same
	/// outcome (DECISIONS 2026-10-03: GNU on Linux, not Git for Windows' quirks): an NTSTATUS crash is
	/// 128 + the matching signal (access violation 139, as Git Bash also says), any other code its low
	/// byte (-1 is 255, 256 is 0). `$?` was the raw code (-1, 256) until 2026-10-08; Git Bash gives
	/// 127 for -1, Ctrl+C and divide-by-zero, which reads as "command not found".</summary>
	internal static int ShellStatus(int code) => unchecked((uint)code) switch
		{
		0xC0000005 or 0xC00000FD               => 139,   // access violation, stack overflow: SIGSEGV
		0xC000001D or 0xC0000096               => 132,   // illegal, privileged instruction: SIGILL
		0xC0000094 or 0xC000008E or 0xC0000095 => 136,   // integer / float divide by zero, overflow: SIGFPE
		0xC000013A                             => 130,   // ended by Ctrl+C: SIGINT
		0x80000003                             => 133,   // breakpoint: SIGTRAP
		0xC0000409                             => 134,   // fail-fast (abort, buffer overrun): SIGABRT
		0xC0000044                             => 137,   // quota exceeded: `ulimit -t`'s CPU time ran out; Windows ends it at once, as Linux's KILL at the hard limit `ulimit -t` sets (GNU: 137, measured)
		_                                      => code & 0xFF,
		};

	/// <summary>A here-document or here-string body. An expansion error in it (`set -u` on an unset
	/// name, `${x:?}`) fails the COMMAND with status 1 and the shell goes on, as in bash; in any
	/// other word it ends a non-interactive shell.</summary>
	private string ExpandRedirectBody(Word body)
		{
		try { return _expander.ExpandToString(body); }
		catch (FatalShellException ex) when (ex.ExpansionError) { throw new RedirectException(ex.Message); }
		}

	/// <summary>A redirect to or from a device file, as the redirect it amounts to on Linux:
	/// `> /dev/zero` and `> /dev/urandom` discard, like /dev/null; `> /dev/fd/1` and `> /dev/fd/2` are
	/// /dev/stdout and /dev/stderr; `> /dev/fd/N` and `< /dev/fd/N` (N ≥ 3) are `>&amp;N` and `&lt;&amp;N`;
	/// `&lt; /dev/stdin` changes nothing (null). Anything else comes back as it was; a device read
	/// (`&lt; /dev/zero`, `&lt; /dev/tty`) is opened by ShellFile.OpenInput. Until 2026-10-10 only
	/// /dev/null, /dev/stdout and /dev/stderr were known.</summary>
	private static RedirectKind? DeviceRedirect(RedirectKind kind, ref string raw, ref string target, bool stdinSet = false, string? stdinWrite = null)
		{
		var dev = ShellFile.Device(raw);
		if (dev is null) return kind;
		bool output = kind is RedirectKind.Output or RedirectKind.Clobber or RedirectKind.Append
		              or RedirectKind.OutputBoth or RedirectKind.AppendBoth;
		if (output && dev is "zero" or "random") { raw = "/dev/null"; return kind; }
		int n = ShellFile.DeviceFd(raw);
		if (n < 0) return kind;
		if (output)
			{
			if (n == 0)
				{
				// `> /dev/stdin`: what descriptor 0 is, opened for writing, as GNU's (bugs list 10): /dev/null, the console,
				// or the file itself, truncated by `>` (raw stays /dev/stdin, for the messages); a pipe still fails
				var w = stdinSet ? stdinWrite : FileTests.StdinForWriting();   // a child's own `< f` first
				if (ReferenceEquals(w, FileTests.StdinIsPipe)) throw new RedirectException($"{raw}: Permission denied");
				if (w is "/dev/null" or "/dev/tty") raw = w;
				else if (w is not null) target = w;
				return kind;
				}
			if (n == 1) raw = "/dev/stdout";
			else if (n == 2) raw = "/dev/stderr";
			else if (n >= 3 && kind is not (RedirectKind.OutputBoth or RedirectKind.AppendBoth)) { raw = n.ToString(); return RedirectKind.OutputDup; }
			return kind;
			}
		if (kind == RedirectKind.Input)
			{
			if (n == 0) return null;
			raw = n.ToString();
			return RedirectKind.InputDup;
			}
		return kind;
		}

	/// <summary>Stdin from /dev/null for the scope: xargs's commands (GNU's), so one cannot eat the items still to come.</summary>
	internal RedirectScope StdinFromNull() => ApplyRedirects([new Redirect(0, RedirectKind.Input, Word.Literal("/dev/null"))]);

	private RedirectScope ApplyRedirects(List<Redirect> redirects)
		{
		var scope = new RedirectScope();
		foreach (var r in redirects)
			{
			// here-documents / here-strings feed stdin directly
			if (r.Kind is RedirectKind.Heredoc or RedirectKind.HeredocStrip or RedirectKind.HereString)
				{
				var text = ExpandRedirectBody(r.Target);
				if (r.Kind == RedirectKind.HereString) text += "\n";
				scope.SaveIn(); scope.SaveRawIn();
				ConsoleMux.SetIn(new HereDocReader(text));
				ConsoleMux.RawIn = null;   // text source: byte builtins fall back to Console.In
				continue;
				}

			string rawTarget;
			try { rawTarget = ExpandRedirectWord(r.Target); }
			catch (RedirectException ex) { throw RedirectFailed(scope, ex.Message); }
			var target    = csPath.Of(rawTarget).ForFiles;
			int fd        = r.Fd ?? 1;
			RedirectKind? kind;
			try { kind = DeviceRedirect(r.Kind, ref rawTarget, ref target); }
			catch (RedirectException ex) { throw RedirectFailed(scope, ex.Message); }
			if (kind is null) continue;   // `< /dev/stdin`: stdin already
			switch (kind)
				{
				case RedirectKind.OutputBoth:
				case RedirectKind.AppendBoth:
					{
					bool append = r.Kind == RedirectKind.AppendBoth;
					if (rawTarget == "/dev/null")
						{
						scope.SaveErr(); ConsoleMux.SetErr(System.IO.TextWriter.Null);
						scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(System.IO.TextWriter.Null); ConsoleMux.Raw = System.IO.Stream.Null;
						break;
						}
					System.IO.FileStream fs;
					try { fs = append ? ShellFile.Append(target) : ShellFile.CreateForRedirect(target); }
					catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
					// ShellEncoding, not the default: StreamWriter's default UTF-8 THROWS on a lone
					// surrogate, so `printf '\xff' > file` died with an encoder error (2026-09-12).
					// Buffered, written when each builtin finishes (Builtins.FlushBuffered, 2026-10-28); one writer for
					// both, so stdout and stderr keep their order.
					var w = new System.IO.StreamWriter(fs, ShellEncoding.Utf8) { AutoFlush = false, NewLine = "\n" };
					scope.TrackInstalled(w);
					scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(w); ConsoleMux.Raw = fs;
					scope.SaveErr(); ConsoleMux.SetErr(w);
					break;
					}
				case RedirectKind.Output:
				case RedirectKind.Clobber:
				case RedirectKind.Append:
					{
					bool append = r.Kind == RedirectKind.Append;
					// `0> f`, `0>> f`, `0>/dev/null`: f is opened for writing on fd 0, so stdin cannot be read ("Bad file
					// descriptor") and stdout is untouched. It was installed as STDOUT: `env X=1 git hash-object --stdin
					// 0> f` wrote git's output into f, and `echo kept 0>/dev/null` printed nothing (git-9d, 2026-11-16)
					if (fd == 0)
						{
						if (rawTarget is not ("/dev/null" or "/dev/stdout" or "/dev/stderr" or "/dev/tty"))
							{
							if (Options.NoClobber && r.Kind == RedirectKind.Output && File.Exists(target))
								{ throw RedirectFailed(scope, $"{rawTarget}: cannot overwrite existing file"); }
							try { (append ? ShellFile.Append(target) : ShellFile.Create(target)).Dispose(); }   // created or emptied, as bash
							catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
							}
						UnreadableStdin(scope);
						break;
						}
					// /dev specials
					if (rawTarget == "/dev/null")
						{
						if (fd == 2) { scope.SaveErr(); ConsoleMux.SetErr(System.IO.TextWriter.Null); }
						else { scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(System.IO.TextWriter.Null); ConsoleMux.Raw = System.IO.Stream.Null; }
						break;
						}
					if (rawTarget == "/dev/stdout") { if (fd == 2) CopyOutToErr(scope); break; }
					if (rawTarget == "/dev/stderr") { if (fd != 2) CopyErrToOut(scope); break; }
					if (rawTarget == "/dev/tty")
						{
						// the console itself (CONOUT$); with none, bash's "No such device or address"
						System.IO.FileStream tty;
						try { tty = new System.IO.FileStream(ShellFile.OpenTty("CONOUT$", ChildLauncher.Access.Device), System.IO.FileAccess.Write); }
						catch (Exception) { throw RedirectFailed(scope, $"{rawTarget}: No such device or address"); }
						var tw = new System.IO.StreamWriter(tty, ShellEncoding.Utf8) { AutoFlush = true, NewLine = "\n" };
						scope.TrackInstalled(tw);
						if (fd == 2) { scope.SaveErr(); ConsoleMux.SetErr(tw); }
						else { scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(tw); ConsoleMux.Raw = tty; }
						break;
						}
					if (fd > 2)
						{
						// 3>file: open a numbered descriptor for later `>&3` / `read -u 3`
						System.IO.FileStream nfs;
						try { nfs = append ? ShellFile.Append(target) : ShellFile.CreateForRedirect(target); }
						catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
						scope.TrackFd(_fds, ShellToken,fd, nfs);
						break;
						}

					if (Options.NoClobber && r.Kind == RedirectKind.Output && File.Exists(target))
						{ throw RedirectFailed(scope, $"{rawTarget}: cannot overwrite existing file"); }
					System.IO.FileStream fs;
					try { fs = append ? ShellFile.Append(target) : ShellFile.CreateForRedirect(target); }
					catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
					// ShellEncoding, not the default: StreamWriter's default UTF-8 THROWS on a lone
					// surrogate, so `printf '\xff' > file` died with an encoder error (2026-09-12).
					// stdout buffered, written when each builtin finishes (Builtins.FlushBuffered, 2026-10-28: it was a
					// write a line, ~5.8 MB/s); `2> file` stays unbuffered, as GNU's stderr.
					var w = new System.IO.StreamWriter(fs, ShellEncoding.Utf8) { AutoFlush = fd == 2, NewLine = "\n" };
					scope.TrackInstalled(w);
					if (fd == 2) { scope.SaveErr(); ConsoleMux.SetErr(w); }              // 2>file → stderr
					else         { scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(w); ConsoleMux.Raw = fs; }
					break;
					}
				case RedirectKind.ReadWrite:
					{
					// `n<> file`: read and write, made if missing, never truncated (bash: O_RDWR|O_CREAT). Not handled
					// in process until 2026-10-17: `exec 5<> f; read -u 5` found no fd 5
					int rfd = r.Fd ?? 0;
					System.IO.FileStream rws;
					try { rws = new System.IO.FileStream(target, System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.ReadWrite, System.IO.FileShare.ReadWrite | System.IO.FileShare.Delete); }
					catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
					if (rfd > 2) { scope.TrackFd(_fds, ShellToken,rfd, rws); break; }
					if (rfd == 0)
						{
						scope.SaveIn(); scope.SaveRawIn();
						var rr = new LfReader(rws);
						scope.TrackInstalled(rr);
						ConsoleMux.SetIn(rr); ConsoleMux.RawIn = rws;
						break;
						}
					var rw = new System.IO.StreamWriter(rws, ShellEncoding.Utf8) { AutoFlush = true, NewLine = "\n" };
					scope.TrackInstalled(rw);
					if (rfd == 2) { scope.SaveErr(); ConsoleMux.SetErr(rw); }
					else         { scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(rw); ConsoleMux.Raw = rws; }
					break;
					}
				case RedirectKind.Input:
					{
					int ifd = r.Fd ?? 0;
					if (ifd is 1 or 2)
						{
						// `1< f`, `2< f`: f opened for reading on fd 1 or 2, so a write there fails ("Bad file descriptor"; a
						// message to stderr is lost). It was taken as numbered descriptor 1 or 2 and stdout written as usual.
						try { ShellFile.OpenInput(target).Dispose(); }
						catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
						if (ifd == 1) UnwritableStdout(scope); else UnwritableStderr(scope);
						break;
						}
					if (ifd > 0)
						{
						// 3<file: open a numbered descriptor for `<&3` / `read -u 3`
						System.IO.Stream ifs;
						try { ifs = ShellFile.OpenInput(target); }   // a file or a device (`3< /dev/zero`)
						catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
						scope.TrackFd(_fds, ShellToken,ifd, ifs);
						break;
						}
					scope.SaveIn(); scope.SaveRawIn();
					if (rawTarget == "/dev/null") { ConsoleMux.SetIn(new System.IO.StringReader("")); ConsoleMux.RawIn = System.IO.Stream.Null; break; }
					System.IO.Stream inFs;
					try { inFs = ShellFile.OpenInput(target); }   // a file or a device (`< /dev/zero`, `< /dev/tty`)
					catch (Exception ex) { throw RedirectFailed(scope, $"{rawTarget}: {RedirectMessage(target, ex, kind is not RedirectKind.Input)}"); }
					var reader = new LfReader(inFs);   // buffers nothing until first read; no BOM sniffing; LF-only lines
					scope.TrackInstalled(reader);
					ConsoleMux.SetIn(reader);
					ConsoleMux.RawIn = inFs;   // byte builtins read the file directly
					break;
					}
				case RedirectKind.OutputDup:
					{
					int ofd = r.Fd ?? 1;
					// the target of a dup is an fd number or "-", never a path: test the RAW word (a
					// pipeline stage that changed directory resolves paths, which turned "1" into
					// "<cwd>/1" -- "ambiguous redirect", caught by the suite 2026-10-03)
					if (rawTarget == "-")
						{
						// n>&- closes n: a write to a closed stdout fails ("Bad file descriptor"; it went nowhere until
						// 2026-11-16), a message to a closed stderr is lost
						if (ofd == 1) UnwritableStdout(scope);
						else if (ofd == 0) UnreadableStdin(scope);
						else if (ofd == 2) UnwritableStderr(scope);
						else scope.TrackFd(_fds, ShellToken,ofd, null);
						break;
						}
					if (!int.TryParse(rawTarget, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int src)) { throw RedirectFailed(scope, $"{rawTarget}: ambiguous redirect"); }
					if (ofd == 0 && src is 1 or 2) { UnreadableStdin(scope); break; }   // 0>&1: stdin is a writing end (it was ignored)
					if (ofd == 1 && src == 2) { CopyErrToOut(scope); break; }          // 1>&2
					if (ofd == 2 && src == 1) { CopyOutToErr(scope); break; }          // 2>&1
					if (ofd > 2 && src <= 2)
						{
						// 3>&1, 4>&2: descriptor N is a copy of where fd 1 or 2 points NOW, so a later
						// `exec >f` leaves it where it was (`exec 3>&1; out=$(cmd 2>&1 >&3)`). It was not
						// made at all until 2026-10-10, and `>&3` said "Bad file descriptor".
						scope.TrackFd(_fds, ShellToken,ofd, StdStream(src), shared: true);
						break;
						}
					if (src > 2)
						{
						if (!_fds.TryGetValue(src, out var s)) { throw RedirectFailed(scope, $"{src}: Bad file descriptor"); }
						if (ofd <= 2 && !s.CanWrite) { throw RedirectFailed(scope, $"{src}: Bad file descriptor"); }   // was an unhandled exception
						LfReader.Release(s);   // a write lands just after what `read -u` used (red team F2)
						if (ofd <= 2) RedirectScope.MarkShared(s);   // fd 1 or 2 writes through it now: `exec 1>&3 3>&-` keeps it
						if (ofd == 1)
							{
							var w = new System.IO.StreamWriter(s, ShellEncoding.Utf8, 1024, leaveOpen: true) { AutoFlush = true, NewLine = "\n" };
							scope.TrackInstalled(w);
							scope.SaveOut(); scope.SaveRaw(); ConsoleMux.SetOut(w); ConsoleMux.Raw = s;
							}
						else if (ofd == 2)
							{
							var w = new System.IO.StreamWriter(s, ShellEncoding.Utf8, 1024, leaveOpen: true) { AutoFlush = true, NewLine = "\n" };
							scope.TrackInstalled(w);
							scope.SaveErr(); ConsoleMux.SetErr(w);
							}
						else scope.TrackFd(_fds, ShellToken,ofd, s, shared: true);      // 4>&3
						}
					break;
					}
				case RedirectKind.InputDup:
					{
					int ifd = r.Fd ?? 0;
					if (rawTarget == "-")   // an fd number or "-", never a path (see OutputDup)
						{
						// n<&- closes n, as n>&-: stdin read as empty, and `1<&-` was ignored, until 2026-11-16
						if (ifd == 0) UnreadableStdin(scope);
						else if (ifd == 1) UnwritableStdout(scope);
						else if (ifd == 2) UnwritableStderr(scope);
						else scope.TrackFd(_fds, ShellToken,ifd, null);
						break;
						}
					if (!int.TryParse(rawTarget, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int src)) { throw RedirectFailed(scope, $"{rawTarget}: ambiguous redirect"); }
					if (ifd == 2 && src == 1) { CopyOutToErr(scope); break; }          // 2<&1 (defensive)
					if (ifd > 2 && src <= 2) { scope.TrackFd(_fds, ShellToken,ifd, StdStream(src), shared: true); break; }      // 3<&0: a copy, as 3>&1
					if (ifd == 0 && src > 2)
						{
						if (!_fds.TryGetValue(src, out var s)) { throw RedirectFailed(scope, $"{src}: Bad file descriptor"); }
						// a file: from where `read -u` stopped, through this command's own reader, which gives back what
						// it read ahead when the scope ends (`head -n1 <&8; read -u 8` as bash); a pipe: through the
						// descriptor's one reader (red team F2)
						LfReader.Release(s);
						var rd = s.CanSeek ? new LfReader(s, leaveOpen: true) : LfReader.ForDescriptor(s);
						if (s.CanSeek) scope.TrackInstalled(rd);
						scope.SaveIn(); scope.SaveRawIn(); ConsoleMux.SetIn(rd); ConsoleMux.RawIn = s;
						}
					break;
					}
				}
			}
		return scope;
		}

	/// <summary>Stdin closed or open for writing (`0<&-`, `0> f`, `0>&1`): a read fails "Bad file descriptor", as bash's
	/// (KNOWN_ISSUES 2026-11-16; it read as empty); a program started from here gets an empty stdin.</summary>
	private static void UnreadableStdin(RedirectScope scope)
		{
		scope.SaveIn(); scope.SaveRawIn();
		ConsoleMux.SetIn(new BadDescriptorReader()); ConsoleMux.RawIn = new BadDescriptorStream(forWrite: false);
		}

	/// <summary>Stdout closed or open for reading (`>&-`, `1<&-`, `1< f`): a write fails "Bad file descriptor", as bash's
	/// (it was written as usual, or nowhere); a program started from here gets NUL.</summary>
	private static void UnwritableStdout(RedirectScope scope)
		{
		scope.SaveOut(); scope.SaveRaw();
		ConsoleMux.SetOut(new BadDescriptorWriter()); ConsoleMux.Raw = new BadDescriptorStream(forWrite: true);
		}

	/// <summary>Stderr closed or open for reading (`2>&-`, `2<&-`, `2< f`): a message there is lost, as bash's; a copy onto
	/// stdout (`>&2`) fails a write. A program started from here gets NUL.</summary>
	private static void UnwritableStderr(RedirectScope scope)
		{
		scope.SaveErr(); ConsoleMux.SetErr(new BadDescriptorWriter(silent: true));
		}

	/// <summary>`1>&2`, `>/dev/stderr`: stdout onto where stderr points; a closed stderr's copy fails a write (bytes too).</summary>
	private static void CopyErrToOut(RedirectScope scope)
		{
		scope.SaveOut();
		if (ConsoleMux.Err is BadDescriptorWriter)
			{ scope.SaveRaw(); ConsoleMux.SetOut(new BadDescriptorWriter()); ConsoleMux.Raw = new BadDescriptorStream(forWrite: true); }
		else
			{
			// the raw byte view moves with it: byte builtins (cat, head -c...) write ConsoleMux.Raw, which stayed on stdout,
			// so `cat f >&2` and `cat >&2 <<EOF` wrote to stdout (bugs list 39, 2026-12-04)
			var err = ConsoleMux.Err;
			ConsoleMux.SetOut(err);
			scope.SaveRaw();
			try { err.Flush(); } catch { }
			ConsoleMux.Raw = err == System.IO.TextWriter.Null ? System.IO.Stream.Null
			               : err is System.IO.StreamWriter sw ? sw.BaseStream
			               : Console.OpenStandardError();
			}
		}

	/// <summary>`2>&1`, `2>/dev/stdout`: stderr onto where stdout points; a closed stdout's copy loses a message.</summary>
	private static void CopyOutToErr(RedirectScope scope)
		{
		scope.SaveErr();
		ConsoleMux.SetErr(ConsoleMux.Out is BadDescriptorWriter ? new BadDescriptorWriter(silent: true) : ConsoleMux.Out);
		}

	/// <summary>A stream onto where fd 0, 1 or 2 points now: the file or pipe it writes or reads, a
	/// `$( )` capture's text, or this process's own handle (for `3>&1`, `4>&2`, `3<&0`).</summary>
	private static System.IO.Stream StdStream(int fd)
		{
		System.IO.Stream Onto(System.IO.TextWriter w) =>
			ReferenceEquals(w, System.IO.TextWriter.Null) ? System.IO.Stream.Null
			: w is System.IO.StreamWriter { BaseStream: var b } ? b
			: new TextWriterStream(w);
		return fd switch
			{
			0 => ConsoleMux.RawIn ?? (ConsoleMux.InSwapped ? System.IO.Stream.Null : new StdinStream()),
			1 => ConsoleMux.OutSwapped ? Onto(ConsoleMux.Out) : Console.OpenStandardOutput(),
			_ => ConsoleMux.ErrSwapped ? Onto(ConsoleMux.Err) : Console.OpenStandardError(),
			};
		}

	/// <summary>Bytes written here go to a text writer (a `$( )` capture), decoded as shell text; a
	/// character split between writes stays whole.</summary>
	private sealed class TextWriterStream(System.IO.TextWriter writer) : System.IO.Stream
		{
		private readonly System.Text.Decoder _decoder = ShellEncoding.Utf8.GetDecoder();
		public override bool CanRead => false;
		public override bool CanSeek => false;
		public override bool CanWrite => true;
		public override long Length => throw new NotSupportedException();
		public override long Position { get => 0; set => throw new NotSupportedException(); }
		public override void Write(byte[] buffer, int offset, int count)
			{
			var chars = new char[count + 4];
			int n = _decoder.GetChars(buffer, offset, count, chars, 0, false);
			lock (writer) { writer.Write(chars, 0, n); writer.Flush(); }
			}
		public override void Flush() { lock (writer) writer.Flush(); }
		public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
		public override long Seek(long offset, System.IO.SeekOrigin origin) => throw new NotSupportedException();
		public override void SetLength(long value) => throw new NotSupportedException();
		}

	// ── compound commands ─────────────────────────────────────────────────────

	private int ExecWithRedirects(Node body, List<Redirect> redirects)
		{
		using var scope = redirects.Count > 0 ? ApplyRedirects(redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		return Execute(body);
		}

	private int ExecSubshell(Subshell ss)
		{
		// In-process subshell (no fork on Windows): variables, cwd, positionals, attributes,
		// functions, options, traps and aliases are restored, and `exit` ends only the subshell.
		// An EXIT trap it set fires as it ends, inside its own redirects.
		var snap = _env.TakeSnapshot();
		var mark = EnterSubshell();
		bool debugOff = SuspendDebug();   // `( )` inherits DEBUG only with -T
		try
			{
			using var scope = ss.Redirects.Count > 0 ? ApplyRedirects(ss.Redirects) : null;
			try   { return Execute(ss.Body); }
			// fatal to the subshell only, and reported inside its own redirects: `( r=2 ) 2>/dev/null` with r
			// readonly is silent in bash (C#Bash printed it after the redirects were gone, until 2026-10-12)
			catch (FatalShellException ex) { Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); return ex.Code; }
			// its EXIT trap reads the status it leaves with in $?, as bash's (it read the one before `exit`: bugs list 45)
			catch (ExitException ex) { _env.LastExitCode = ex.Code; throw; }
			finally { SubshellExitTrap(mark); DropSubshellRedirects(mark); ResumeDebug(debugOff); }
			}
		catch (ExitException ex) { return ex.Code; }
		catch (FatalShellException ex) { Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{ex.Message}"); return ex.Code; }   // a redirect of the subshell's own that failed
		catch (CommandAbortException) { return 1; }   // a bad `$( )` ends the subshell only (phase 3)
		finally { _env.RestoreSnapshot(snap); LeaveSubshell(mark); }
		}

	private int ExecFunctionDef(FunctionDef fd)
		{
		if (_env.IsReadonly(fd.Name) && _functions.ContainsKey(fd.Name))
			throw new EvalException($"{fd.Name}: readonly function");
		SaveFunctionsForSubshell();
		// the file it is defined in, for BASH_SOURCE while it runs (bash's make_function_def)
		_functions[fd.Name] = fd with { DefinedIn = _frames.Count > 0 ? _frames[0].File : TopLevelSource, LineBase = _lineBase };
		return 0;
		}

	private int ExecFunction(FunctionDef fd, List<string> args)
		{
		int callLine = _env.CurrentLine, savedBase = _lineBase;
		_lineBase = fd.LineBase;   // its lines are numbered as where it was defined
		_env.PushScope(args.ToArray());
		PushFrame(new Frame(fd.Name, fd.DefinedIn ?? TopLevelSource, callLine), function: true);
		int savedCall = _callId;
		_callId = ++_callSeq;
		// a function inherits DEBUG and RETURN only with -T or its own trace attribute (`declare -ft`)
		bool debugOff = !Options.FuncTrace && (_tracedFunctions.Count == 0 || !_tracedFunctions.Contains(fd.Name));
		if (debugOff) _debugOff++;
		else if (_traps.Count != 0) DebugTrap(null);   // -T: once more at its entry, `$BASH_COMMAND` the call
		try
			{
			int rc;
			try { rc = fd.Redirects.Count > 0 ? ExecWithRedirects(fd.Body, fd.Redirects) : Execute(fd.Body); }
			catch (ReturnException r) { rc = r.Code; }
			// RETURN, still in the function's frame (`${FUNCNAME[0]}` is it): with -T, or set by this call
			if (_traps.Count != 0 && ((!debugOff && _debugOff == 0) || _returnTrapCall == _callId))
				rc = ReturnTrap(rc, fd.Line > 0 ? fd.Line + fd.LineBase : _env.CurrentLine);   // bash: the definition's line
			return rc;
			}
		finally
			{
			if (debugOff) _debugOff--;
			_callId = savedCall;
			_env.PopScope();
			_lineBase = savedBase;
			PopFrame(function: true);
			}
		}

	private int ExecArithFor(ArithForCommand af)
		{
		using var scope = af.Redirects.Count > 0 ? ApplyRedirects(af.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		// DEBUG before the init, each test and each step, as `((part))` (bash); then the part is evaluated (1 when empty)
		long Part(int part, string expr)
			{
			// set -x: `(( j=0 ))`, `(( j<2 ))`, `(( j++  ))`, as bash (the part with its front trimmed), expanded once (`(( i=5
			// ))` for `i=$y`), an empty part `(( 1 ))`; it showed `$y` as written and nothing for an empty part (red team F12)
			string? expanded = null;
			if (Options.XTrace)
				{
				var text = af.Heads[part].Length > 4 ? af.Heads[part][2..^2] : "";
				expanded = text.Trim().Length == 0 ? "1" : _expander.ExpandArithText(text);
				Xtrace($"(( {expanded} ))");
				}
			if (_traps.Count != 0) { SetCommand(af.Heads[part]); DebugTrap(null); }
			if (expr.Length == 0) return 1;
			// an error in a part ends the loop with status 1, as bash's (it was 2 through the generic handler)
			try { return expanded is not null ? _expander.EvalExpandedArithmetic(expanded, command: true) : _expander.EvalArithmetic(expr, command: true); }
			catch (ArithException ex)
				{
				Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}((: {ex.Message}");
				throw new ArithForFailed();
				}
			}
		try { return ArithForLoop(); }
		catch (ArithForFailed) { _env.LastExitCode = 1; return 1; }

		int ArithForLoop()
		{
		Part(0, af.Init);
		int code = 0;
		while (true)
			{
			CheckInterrupt();
			if (Part(1, af.Condition) == 0) break;
			try   { code = Execute(af.Body); }
			catch (BreakException b)    { if (b.Levels <= 1) break;    throw new BreakException(b.Levels - 1); }
			catch (ContinueException c) { if (c.Levels > 1) throw new ContinueException(c.Levels - 1); }
			Part(2, af.Step);
			}
		return code;
		}
		}

	// a `for (( ))` part's arithmetic error, reported where it happened: ends that loop only
	private sealed class ArithForFailed : Exception;

	/// <summary>Run a condition (if/while/until) with errexit suppressed.</summary>
	private int ExecCondition(Node cond)
		{
		_errexitSuppress++;
		try { return Execute(cond); }
		finally { _errexitSuppress--; }
		}

	private int ExecIf(IfCommand ic)
		{
		using var scope = ic.Redirects.Count > 0 ? ApplyRedirects(ic.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		if (ExecCondition(ic.Condition) == 0)
			return Execute(ic.Then);
		foreach (var (cond, body) in ic.Elifs)
			if (ExecCondition(cond) == 0)
				return Execute(body);
		return ic.Else is not null ? Execute(ic.Else) : 0;
		}

	private int ExecWhile(WhileCommand wc)
		{
		using var scope = wc.Redirects.Count > 0 ? ApplyRedirects(wc.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		int code = 0;
		while (true)
			{
			CheckInterrupt();
			int condCode = ExecCondition(wc.Condition);
			bool condMet = wc.Until ? condCode != 0 : condCode == 0;
			if (!condMet) break;
			try   { code = Execute(wc.Body); }
			catch (BreakException b)    { if (b.Levels <= 1) break;    throw new BreakException(b.Levels - 1); }
			catch (ContinueException c) { if (c.Levels <= 1) continue; throw new ContinueException(c.Levels - 1); }
			}
		return code;
		}

	/// <summary>A bash construct C#Bash parses but does not run (`select`, `coproc`): says so, with the link to ask
	/// for it, counted in the request log (<see cref="NotAvailable.Lines"/>), status 2 as `complete`'s; the script
	/// goes on (DECISIONS 2026-11-22).</summary>
	private int NotAvailableHere(string keyword, string feature)
		{
		foreach (var line in NotAvailable.Lines($"{ErrorPrefix}{keyword}: ", feature)) Console.Error.WriteLine(line);
		return 2;
		}

	private static string ForHead(ForCommand fc) =>
		fc.Words.Count == 0 ? $"for {fc.Variable} in \"$@\"" : Bash.Parser.CommandText.Render(fc.Span);

	private int ExecFor(ForCommand fc)
		{
		using var scope = fc.Redirects.Count > 0 ? ApplyRedirects(fc.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		var words = fc.Words.Count > 0
			? fc.Words.SelectMany(_expander.ExpandToFields).ToList()
			: _env.GetPositionals();

		int code = 0;
		string? head = null;   // `for i in a b`, rendered once, for each turn's DEBUG trap
		foreach (var word in words)
			{
			CheckInterrupt();
			// each turn, as written (bash); with no list, the list it means: `for i in "$@"` (it showed `for i`, red team F12)
			if (Options.XTrace) Xtrace(head ??= ForHead(fc));
			if (_traps.Count != 0)
				{
				SetCommand(head ??= ForHead(fc));
				DebugTrap(null);
				}
			_env.Set(fc.Variable, word);
			try   { code = Execute(fc.Body); }
			catch (BreakException b)    { if (b.Levels <= 1) break;    throw new BreakException(b.Levels - 1); }
			catch (ContinueException c) { if (c.Levels <= 1) continue; throw new ContinueException(c.Levels - 1); }
			}
		return code;
		}

	private int ExecCase(CaseCommand cc)
		{
		using var scope = cc.Redirects.Count > 0 ? ApplyRedirects(cc.Redirects) : null;   // no redirects: no scope (measured: ~72 B + 3 objects per command)
		if (Options.XTrace) Xtrace($"case {Bash.Parser.CommandText.Render(cc.Span)} in");   // the word as written (bash)
		if (_traps.Count != 0)
			{
			SetCommand($"case {Bash.Parser.CommandText.Render(cc.Span)} in ");   // bash's own text, trailing space and all
			DebugTrap(null);
			}
		var subject = _expander.ExpandToString(cc.Subject);
		// a matched branch runs, then its terminator decides: `;;` stops, `;&` runs the next branch's
		// commands without testing it, `;;&` goes on testing the branches after it (bash)
		int code = 0;
		bool fall = false;
		for (int i = 0; i < cc.Items.Count; i++)
			{
			var item = cc.Items[i];
			bool hit = fall;
			if (!hit)
				foreach (var pat in item.Patterns)   // patterns expand lazily, up to the first match, as before
					if (Glob.Match(_expander.ExpandToPattern(pat), subject, Options.NoCaseMatch)) { hit = true; break; }
			if (!hit) continue;
			code = item.Body is not null ? Execute(item.Body) : 0;
			if (item.Terminator == CaseTerminator.Break) return code;
			fall = item.Terminator == CaseTerminator.FallThrough;
			}
		return code;
		}

	// ── [[ ]] ─────────────────────────────────────────────────────────────────

	private int ExecConditional(ConditionalExpression ce)
		{
		using var scope = ce.Redirects.Count > 0 ? ApplyRedirects(ce.Redirects) : null;
		_errexitSuppress++;
		try { _condFalseStatus = 1; return EvalCondExpr(ce.Expr) ? 0 : _condFalseStatus; }
		finally { _errexitSuppress--; }
		}

	private bool EvalCondExpr(CondExpr expr) => expr switch
		{
		CondAnd a    => EvalCondExpr(a.Left) && EvalCondExpr(a.Right),
		CondOr  o    => EvalCondExpr(o.Left) || EvalCondExpr(o.Right),
		CondNot n    => CondNegated(n),
		CondGroup g  => EvalCondExpr(g.Inner),
		_            => EvalCondPrimary(expr),
		};

	/// <summary>The status a false `[[ ]]` returns: 1, or the failed test's own (2 for an invalid regex) when that test
	/// was the last one evaluated, as bash's.</summary>
	private int _condFalseStatus = 1;

	/// <summary>A test that could not be evaluated, as bash treats one: false, and `[[ ]]` goes on (`[[ a =~ [[:foo:]] ||
	/// -n x ]]` is 0); <see cref="Status"/> is `[[ ]]`'s when it ends on it. Its message, if any, is already printed,
	/// inside `[[ ]]`'s redirections. The whole `[[ ]]` stopped, status 2, until 2026-11-07.</summary>
	private sealed class CondTestError(int status) : Exception { public int Status { get; } = status; }

	private bool CondNegated(CondNot n) { bool r = !EvalCondNot(n); _condFalseStatus = 1; return r; }

	private bool EvalCondPrimary(CondExpr expr)
		{
		try
			{
			bool r = expr switch
				{
				CondUnary u  => EvalCondUnary(u.Op, CondTraced(u.Op, _expander.ExpandToString(u.Operand))),
				CondBinary b => EvalCondBinary(b),
				CondWord w   => CondTraced("-n", _expander.ExpandToString(w.Value)).Length > 0,   // bash traces a lone word as -n
				_ => false
				};
			_condFalseStatus = 1;   // set after the operands' expansions, which may run a `[[ ]]` of their own
			return r;
			}
		catch (CondTestError e) { _condFalseStatus = e.Status; return false; }
		}

	/// <summary>set -x traces each `[[ ]]` test as it is evaluated, its operands expanded (bash: `+ [[ a b == a* ]]`,
	/// one line per primary); `[[ ]]` was not traced (2026-10-17). The line is built only under set -x: every
	/// `[[ ]]` test passes through here (2026-10-18, review R4).</summary>
	private void CondTrace(string a, string b, string? c = null)
		{
		// an empty operand shows as '' (`[[ -z '' ]]`), as bash; it showed as nothing (red team F12)
		static string E(string s) => s.Length == 0 ? "''" : s;
		if (Options.XTrace) Xtrace(c is null ? $"[[ {_condNot}{E(a)} {E(b)} ]]" : $"[[ {_condNot}{E(a)} {E(b)} {E(c)} ]]");
		_condNot = "";
		}

	// a `!` waiting for the primary it negates, which bash prints with it (`+ [[ ! -z a b ]]`)
	private string _condNot = "";

	private bool EvalCondNot(CondNot n)
		{
		_condNot += "! ";
		try   { return EvalCondExpr(n.Operand); }
		finally { _condNot = ""; }
		}

	private string CondTraced(string op, string val) { CondTrace(op, val); return val; }

	private bool EvalCondUnary(string op, string val)
		{
		switch (op)
			{
			case "-v":
				{
				int lb = val.IndexOf('[');
				if (lb > 0 && val.EndsWith(']'))
					{
					var n = val[..lb]; var sub = val[(lb + 1)..^1];
					if (sub is "@" or "*") return _env.GetArrayLength(n) > 0 || _env.GetAssocLength(n) > 0;
					if (_env.IsAssoc(n)) return _env.HasAssocElement(n, sub);
					return _env.HasArrayElement(n, (int)_expander.EvalArithmetic(sub));
					}
				return _env.IsSet(val);
				}
			case "-o":
				return Options.LongOptions().Any(o => o.Name == val && o.On);
			case "-R": return false;
			}
		return FileTests.Unary(op, val) ?? throw new EvalException($"{op}: unary operator expected");
		}

	private bool EvalCondBinary(CondBinary b)
		{
		string left = _expander.ExpandToString(b.Left);
		switch (b.Op)
			{
			case "=" or "==" or "!=":
				{
				var shown = Options.XTrace ? new System.Text.StringBuilder() : null;
				// extglob always, as bash's [[ ]] (a pattern from a variable too: `p='!(x)'; [[ y == $p ]]` is true)
				var glob = _expander.ExpandToPattern(b.Right, shown, extglob: true);
				CondTrace(left, b.Op, shown?.ToString() ?? "");
				return Glob.Match(glob, left, Options.NoCaseMatch, extglob: true) == (b.Op != "!=");
				}
			case "=~":
				{
				var pattern = _expander.ExpandToRegex(b.Right);
				CondTrace(left, b.Op, pattern);
				System.Text.RegularExpressions.Match m;
				try
					{
					// glibc's bracket expressions made .NET's ([[:digit:]] was read as the set `[:digt` then `]`, 2026-11-07)
					m = System.Text.RegularExpressions.Regex.Match(left, Builtins.PosixBrackets(Builtins.EndAnchors(pattern)),
						Options.NoCaseMatch ? System.Text.RegularExpressions.RegexOptions.IgnoreCase : System.Text.RegularExpressions.RegexOptions.None);
					}
				catch (ArgumentException) { throw new CondTestError(2); }   // bash says nothing: status 2 (2026-11-07; it printed one)
				if (m.Success)
					{
					var groups = new List<string>();
					for (int i = 0; i < m.Groups.Count; i++) groups.Add(m.Groups[i].Value);
					_env.SetArrayFromList("BASH_REMATCH", groups);
					}
				else _env.SetArrayFromList("BASH_REMATCH", []);
				return m.Success;
				}
			}
		string right = _expander.ExpandToString(b.Right);
		CondTrace(left, b.Op, right);
		switch (b.Op)
			{
			case "<": return string.Compare(left, right, StringComparison.Ordinal) < 0;
			case ">": return string.Compare(left, right, StringComparison.Ordinal) > 0;
			case "-eq": case "-ne": case "-lt": case "-le": case "-gt": case "-ge":
				{
				long l, r;
				try
					{
					l = _expander.EvalArithmetic(left.Length == 0 ? "0" : left, command: true);
					r = _expander.EvalArithmetic(right.Length == 0 ? "0" : right, command: true);
					}
				// reported here, inside `[[ ]]`'s redirections (`2>/dev/null` silences it), and the test is false, as bash's:
				// it escaped them and stopped the whole `[[ ]]` with status 2 (2026-11-07). The words are still C#Bash's.
				catch (EvalException ex) when (ex is not FatalShellException)
					{
					Console.Error.WriteLine($"{ex.Prefix ?? ErrorPrefix}{(ex is ArithException ? "[[: " : "")}{ex.Message}");   // bash: `[[: 1+: syntax error …`
					throw new CondTestError(1);
					}
				return b.Op switch
					{
					"-eq" => l == r, "-ne" => l != r, "-lt" => l < r,
					"-le" => l <= r, "-gt" => l > r, _ => l >= r,
					};
				}
			}
		return FileTests.Binary(b.Op, left, right) ?? throw new EvalException($"{b.Op}: binary operator expected");
		}

	// ── glob matching (case patterns + basic filename glob) ───────────────────

	public static bool GlobMatch(string pattern, string input) => Glob.Match(pattern, input);
	}

// ── redirect scope RAII ───────────────────────────────────────────────────────

internal sealed class RedirectScope : IDisposable
	{
	// Saved ConsoleMux *slots* (null = the real stream), restored on dispose.
	private System.IO.TextWriter? _savedOut;
	private System.IO.TextWriter? _savedErr;
	private System.IO.TextReader? _savedIn;
	private bool _outSaved, _errSaved, _inSaved;
	private System.IO.Stream? _savedRaw;
	private bool _rawSaved;
	private System.IO.Stream? _savedRawIn;
	private bool _rawInSaved;

	// The writers/readers we installed — must be disposed to release file handles.
	private readonly List<IDisposable> _installed = [];

	// Numbered descriptors (3+) this scope opened or replaced: restored on dispose.
	private readonly List<(Dictionary<int, System.IO.Stream> table, int fd, System.IO.Stream? previous, System.IO.Stream? opened, bool shared)> _fds = [];

	/// <summary>Install <paramref name="stream"/> as descriptor <paramref name="fd"/> (null
	/// closes it). The previous stream comes back when the scope is disposed; the new one
	/// is closed then, unless <paramref name="shared"/> (a dup of another descriptor).
	/// <paramref name="shell"/> is the shell doing it (Evaluator.ShellToken): a stream it opens is its own.</summary>
	public void TrackFd(Dictionary<int, System.IO.Stream> table, object shell, int fd, System.IO.Stream? stream, bool shared = false)
		{
		table.TryGetValue(fd, out var prev);
		_fds.Add((table, fd, prev, stream, shared));
		if (stream is not null && shared) MarkShared(stream);
		if (stream is not null && !shared) s_owner.AddOrUpdate(stream, shell);
		if (stream is null)
			{
			// n>&- : close the descriptor now (its owner scope may be permanent). A stream another
			// descriptor also uses (a copy: `exec 3>&1`, or `exec 1>&3`) stays open, as closing one of
			// two dup'd fds does: disposing it broke fd 1 after `exec 1>&3 3>&-` (2026-10-10). So does one
			// an enclosing shell opened (a subshell, pipeline stage or job closing an inherited descriptor):
			// only the descriptor goes, back when this scope ends. Disposing it lost the parent's later
			// `echo A >&3` ("Bad file descriptor") and `read -u 3` (red team F1, 2026-10-19).
			table.Remove(fd);
			if (prev is not null && !IsShared(prev) && (!s_owner.TryGetValue(prev, out var owner) || ReferenceEquals(owner, shell)))
				{ try { prev.Flush(); prev.Dispose(); } catch { } }
			}
		else table[fd] = stream;
		}

	/// <summary>The shell that opened each descriptor's stream (TrackFd).</summary>
	private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<System.IO.Stream, object> s_owner = new();

	private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<System.IO.Stream, object> s_shared = new();
	/// <summary>The stream is used by more than one descriptor: closing one leaves it open.</summary>
	public static void MarkShared(System.IO.Stream s) => s_shared.AddOrUpdate(s, s_shared);
	private static bool IsShared(System.IO.Stream s) => s_shared.TryGetValue(s, out _);

	public void SaveOut() { if (!_outSaved) { _savedOut = ConsoleMux.OutSlot; _outSaved = true; } }
	public void SaveErr() { if (!_errSaved) { _savedErr = ConsoleMux.ErrSlot; _errSaved = true; } }
	public void SaveIn()  { if (!_inSaved)  { _savedIn  = ConsoleMux.InSlot;  _inSaved  = true; } }
	public void SaveRaw() { if (!_rawSaved) { _savedRaw = ConsoleMux.Raw; _rawSaved = true; } }
	public void SaveRawIn() { if (!_rawInSaved) { _savedRawIn = ConsoleMux.RawIn; _rawInSaved = true; } }

	public void TrackInstalled(IDisposable d) => _installed.Add(d);
	public IDisposable LastInstalled => _installed[^1];

	public void Dispose()
		{
		if (_outSaved)
			{
			var current = ConsoleMux.Out;
			ConsoleMux.SetOut(_savedOut);
			_savedOut = null; _outSaved = false;
			try { current.Flush(); } catch { }
			}
		if (_errSaved)
			{
			ConsoleMux.SetErr(_savedErr);
			_savedErr = null; _errSaved = false;
			}
		if (_inSaved)
			{
			ConsoleMux.SetIn(_savedIn);
			_savedIn = null; _inSaved = false;
			}
		if (_rawSaved)
			{
			ConsoleMux.Raw = _savedRaw;
			_savedRaw = null; _rawSaved = false;
			}
		if (_rawInSaved)
			{
			ConsoleMux.RawIn = _savedRawIn;
			_savedRawIn = null; _rawInSaved = false;
			}
		// Dispose file streams after restoring Console — order matters so
		// the Flush above goes to the real console, not the file.
		foreach (var d in _installed)
			try { d.Dispose(); } catch { }
		_installed.Clear();
		// Restore numbered descriptors in reverse order of installation.
		for (int i = _fds.Count - 1; i >= 0; i--)
			{
			var (table, fd, prev, opened, shared) = _fds[i];
			if (opened is not null && !shared) { try { opened.Flush(); opened.Dispose(); } catch { } }
			if (prev is null) table.Remove(fd); else table[fd] = prev;
			}
		_fds.Clear();
		}
	}
