// launch: starts one process the way the tests need it, in place of the C# the PowerShell helpers embedded
// (tests/run-tests.ps1's DetachedRun, tests/fixtures/console-kind.ps1, tests/detach/consoleless.ps1; the architect,
// 2026-11-14: PowerShell removed before the next publish).
//
//   launch --detached|--windowless|--window [--timeout <s>] [--cwd <dir>] [--stderr nul|out] [--repeat <n>]
//          [--console-stdin] [--keys <ms> <text>] [--ctrl-c <ms>]
//          (--out <file> | --print) (--cmdline <line> | -- <exe> [args...])
//
//   --detached    DETACHED_PROCESS: no console at all, as Claude Code starts its tool shell
//   --windowless  a console with no window (CREATE_NO_WINDOW), as Claude Code gives its shell's children
//   --window      a console with a window, hidden (CREATE_NEW_CONSOLE + SW_HIDE), as a classic console gives
// stdin is NUL; stdout goes to --out's file, or with --print to a temporary file printed afterwards with CRs removed
// (and "TIMEOUT" after it when the child was killed); stderr is NUL unless --stderr out (then with stdout).
// --cmdline is used as written; after `--` each argument is quoted as CreateProcess expects.
// --console-stdin: the child's standard handles are its own console's (stdin is the console, as in a window); it writes
// --out itself (pass the path to it). --keys <ms> <text>: after <ms>, types <text> into the child's console (`\n` as
// Enter, character 3 as Ctrl+C typed: it reaches a reader as a key; Windows raises no Ctrl+C signal for typed-in input).
// --ctrl-c <ms>: after <ms>, Ctrl+C to the child's console (the event a keypress raises; a test that needs one).
// --repeat runs the command n times in turn from this one process (each output printed), as Claude Code starts its
// calls: a parent that outlives each run (the session's keeper is tied to it).
// Exit: the child's exit code (the last run's); 124 when it ran past --timeout (default 120 s) and was killed with its children.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

static class Launch
	{
	static int Main(string[] args)
		{
		// a child gets Ctrl+C as in a console of its own: the "ignore Ctrl+C" a process inherits (Claude Code's tools run
		// with it) is cleared here, before any child starts, so a test can send one (2026-12-19)
		SetConsoleCtrlHandler(IntPtr.Zero, false);
		string kind = "", cwd = Directory.GetCurrentDirectory(), outFile = null, cmdline = null;
		bool print = false, stderrOut = false; uint timeoutMs = 120_000; int repeat = 1;
		int i = 0;
		for (; i < args.Length; i++)
			{
			switch (args[i])
				{
				case "--detached": case "--windowless": case "--window": kind = args[i][2..]; break;
				case "--timeout" when i + 1 < args.Length && uint.TryParse(args[i + 1], out uint s) && s > 0: timeoutMs = s * 1000; i++; break;
				case "--cwd" when i + 1 < args.Length: cwd = args[++i]; break;
				case "--out" when i + 1 < args.Length: outFile = args[++i]; break;
				case "--print": print = true; break;
				case "--console-stdin": s_consoleStdin = true; break;
				case "--ctrl-c" when i + 1 < args.Length && int.TryParse(args[i + 1], out int cms) && cms >= 0: s_ctrlCDelay = cms; i++; break;
				case "--keys" when i + 2 < args.Length && int.TryParse(args[i + 1], out int ms) && ms >= 0: s_keysDelay = ms; s_keys = args[i + 2]; i += 2; break;
				case "--repeat" when i + 1 < args.Length && int.TryParse(args[i + 1], out int n) && n > 0: repeat = n; i++; break;
				case "--stderr" when i + 1 < args.Length && args[i + 1] is "nul" or "out": stderrOut = args[++i] == "out"; break;
				case "--cmdline" when i + 1 < args.Length: cmdline = args[++i]; break;
				case "--": i++; goto done;
				default: return Usage($"unknown or incomplete option '{args[i]}'");
				}
			}
		done:
		if (kind == "") return Usage("one of --detached, --windowless, --window");
		if ((outFile is null) == !print) return Usage("one of --out <file> or --print");
		if (cmdline is null)
			{
			if (i >= args.Length) return Usage("a --cmdline or `-- <exe> [args...]`");
			var sb = new StringBuilder();
			if (args[i].IndexOfAny(new[] { '/', '\\' }) >= 0) args[i] = Path.GetFullPath(args[i]);   // as benchtimer: a path is made full
			for (int k = i; k < args.Length; k++) { if (sb.Length > 0) sb.Append(' '); sb.Append(Quote(args[k])); }
			cmdline = sb.ToString();
			}
		string file = outFile ?? Path.GetTempFileName();
		try
			{
			int code = 0; bool timedOut = false;
			for (int r = 0; r < repeat && !timedOut; r++)   // --repeat: the same parent starts each run, as Claude Code its calls
				{
				code = Run(kind, cmdline, cwd, file, stderrOut, timeoutMs, out timedOut);
				if (print)
					{
					var text = ReadShared(file).Replace("\r", "");
					var stdout = Console.OpenStandardOutput();
					var bytes = Encoding.UTF8.GetBytes(text);
					stdout.Write(bytes, 0, bytes.Length);
					if (timedOut) { var t = Encoding.UTF8.GetBytes("TIMEOUT\n"); stdout.Write(t, 0, t.Length); }
					stdout.Flush();
					}
				}
			return timedOut ? 124 : code;
			}
		catch (Exception e) { Console.Error.WriteLine("launch: " + e.Message + " [" + cmdline + "]"); return 125; }
		finally { if (print) try { File.Delete(file); } catch (IOException) { } }
		}

	static int Usage(string why)
		{
		Console.Error.WriteLine("launch: " + why);
		Console.Error.WriteLine("usage: launch --detached|--windowless|--window [--timeout <s>] [--cwd <dir>] [--stderr nul|out] [--repeat <n>] [--console-stdin] [--keys <ms> <text>] [--ctrl-c <ms>] (--out <file> | --print) (--cmdline <line> | -- <exe> [args...])");
		return 2;
		}

	static string ReadShared(string path)
		{
		using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		using var r = new StreamReader(fs, new UTF8Encoding(false));
		return r.ReadToEnd();
		}

	// CreateProcess's quoting, as benchtimer quotes (a backslash run before a quote is doubled)
	static string Quote(string a)
		{
		if (a.Length > 0 && a.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return a;
		var sb = new StringBuilder("\"");
		int bs = 0;
		foreach (char c in a)
			{
			if (c == '\\') { bs++; continue; }
			if (c == '"') { sb.Append('\\', bs * 2 + 1); bs = 0; sb.Append('"'); continue; }
			sb.Append('\\', bs); bs = 0; sb.Append(c);
			}
		sb.Append('\\', bs * 2).Append('"');
		return sb.ToString();
		}

	static int Run(string kind, string commandLine, string cwd, string outFile, bool stderrOut, uint timeoutMs, out bool timedOut)
		{
		var sa = new SECURITY_ATTRIBUTES { nLength = Marshal.SizeOf<SECURITY_ATTRIBUTES>(), bInheritHandle = 1 };
		IntPtr nul = CreateFileW("NUL", 0xC0000000, 3, ref sa, 3, 0x80, IntPtr.Zero);
		IntPtr outH = CreateFileW(outFile, 0x40000000, 3, ref sa, 2, 0x80, IntPtr.Zero);   // GENERIC_WRITE, CREATE_ALWAYS
		if (outH == new IntPtr(-1)) { CloseHandle(nul); throw new Win32Exception(Marshal.GetLastWin32Error(), "cannot open " + outFile); }
		var si = new STARTUPINFO { cb = Marshal.SizeOf<STARTUPINFO>(), dwFlags = 0x100, hStdInput = nul, hStdOutput = outH, hStdError = stderrOut ? outH : nul };
		if (s_consoleStdin) si.dwFlags = 0;   // the child's std handles are its own console's: stdin is the console (it writes --out itself)
		uint flags = 0x400;   // CREATE_UNICODE_ENVIRONMENT
		if (kind == "detached") flags |= 0x8;                 // DETACHED_PROCESS
		else if (kind == "windowless") flags |= 0x08000000;   // CREATE_NO_WINDOW
		else { flags |= 0x10; si.dwFlags |= 0x1; si.wShowWindow = 0; }   // CREATE_NEW_CONSOLE, STARTF_USESHOWWINDOW, SW_HIDE
		bool ok = CreateProcessW(null, new StringBuilder(commandLine), IntPtr.Zero, IntPtr.Zero, true, flags, IntPtr.Zero, cwd, ref si, out PROCESS_INFORMATION pi);
		CloseHandle(nul); CloseHandle(outH);
		if (!ok) throw new Win32Exception(Marshal.GetLastWin32Error());
		if (s_keys is not null && WaitForSingleObject(pi.hProcess, (uint)s_keysDelay) != 0) TypeKeys((uint)pi.dwProcessId, s_keys);
		if (s_ctrlCDelay >= 0 && WaitForSingleObject(pi.hProcess, (uint)s_ctrlCDelay) != 0) SendCtrlC((uint)pi.dwProcessId);
		timedOut = WaitForSingleObject(pi.hProcess, timeoutMs) != 0;
		if (timedOut)
			{
			try { using var p = Process.GetProcessById(pi.dwProcessId); p.Kill(entireProcessTree: true); } catch (Exception) { }
			WaitForSingleObject(pi.hProcess, 10_000);
			}
		GetExitCodeProcess(pi.hProcess, out uint code);
		CloseHandle(pi.hThread); CloseHandle(pi.hProcess);
		return (int)code;
		}

	static bool s_consoleStdin; static string s_keys; static int s_keysDelay; static int s_ctrlCDelay = -1;

	/// <summary>--ctrl-c: Ctrl+C to every process on the console of process <paramref name="pid"/>, the event a keypress there
	/// raises (GenerateConsoleCtrlEvent on that console; this process ignores it meanwhile).</summary>
	static void SendCtrlC(uint pid)
		{
		FreeConsole();
		if (!AttachConsole(pid)) { Console.Error.WriteLine("launch: --ctrl-c: cannot attach to the console of " + pid); return; }
		SetConsoleCtrlHandler(IntPtr.Zero, true);
		GenerateConsoleCtrlEvent(0, 0);
		FreeConsole();
		}
	[DllImport("kernel32.dll")] static extern bool GenerateConsoleCtrlEvent(uint ev, uint group);

	/// <summary>--keys: types <paramref name="text"/> into the console of process <paramref name="pid"/> (a key down and up per
	/// character, `\n` as Enter), as a person at that console would.</summary>
	static void TypeKeys(uint pid, string text)
		{
		FreeConsole();
		if (!AttachConsole(pid)) { Console.Error.WriteLine("launch: --keys: cannot attach to the console of " + pid); return; }
		var sa = new SECURITY_ATTRIBUTES { nLength = Marshal.SizeOf<SECURITY_ATTRIBUTES>() };
		IntPtr conin = CreateFileW("CONIN$", 0xC0000000, 3, ref sa, 3, 0, IntPtr.Zero);
		var recs = new List<KEY_INPUT>();
		foreach (char ch in text)
			{
			char c = ch == (char)10 ? (char)13 : ch;
			ushort vk = c == (char)13 ? (ushort)0x0D : (ushort)(VkKeyScanW(c) & 0xFF);
			uint ctrl = c == (char)3 ? 0x8u : 0;   // character 3 is Ctrl+C typed: the C key with the left Ctrl down
			if (c == (char)3) vk = 0x43;
			recs.Add(new KEY_INPUT { EventType = 1, bKeyDown = 1, wRepeatCount = 1, wVirtualKeyCode = vk, UnicodeChar = c, dwControlKeyState = ctrl });
			recs.Add(new KEY_INPUT { EventType = 1, bKeyDown = 0, wRepeatCount = 1, wVirtualKeyCode = vk, UnicodeChar = c, dwControlKeyState = ctrl });
			}
		WriteConsoleInputW(conin, recs.ToArray(), recs.Count, out _);
		CloseHandle(conin);
		FreeConsole();
		}
	[StructLayout(LayoutKind.Explicit, Size = 20)]
	struct KEY_INPUT
		{
		[FieldOffset(0)] public ushort EventType; [FieldOffset(4)] public int bKeyDown; [FieldOffset(8)] public ushort wRepeatCount;
		[FieldOffset(10)] public ushort wVirtualKeyCode; [FieldOffset(12)] public ushort wVirtualScanCode; [FieldOffset(14)] public char UnicodeChar;
		[FieldOffset(16)] public uint dwControlKeyState;
		}
	[DllImport("kernel32.dll")] static extern bool FreeConsole();
	[DllImport("kernel32.dll")] static extern bool AttachConsole(uint pid);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool WriteConsoleInputW(IntPtr h, KEY_INPUT[] recs, int n, out int written);
	[DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern short VkKeyScanW(char c);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	struct STARTUPINFO
		{
		public int cb; public string lpReserved, lpDesktop, lpTitle;
		public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
		public short wShowWindow, cbReserved2; public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
		}
	[StructLayout(LayoutKind.Sequential)] struct PROCESS_INFORMATION { public IntPtr hProcess, hThread; public int dwProcessId, dwThreadId; }
	[StructLayout(LayoutKind.Sequential)] struct SECURITY_ATTRIBUTES { public int nLength; public IntPtr lpSecurityDescriptor; public int bInheritHandle; }
	[DllImport("kernel32.dll")]
	static extern bool SetConsoleCtrlHandler(IntPtr handler, bool add);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	static extern bool CreateProcessW(string app, StringBuilder cmd, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string cwd, ref STARTUPINFO si, out PROCESS_INFORMATION pi);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	static extern IntPtr CreateFileW(string name, uint access, uint share, ref SECURITY_ATTRIBUTES sa, uint disp, uint flags, IntPtr tmpl);
	[DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr h, uint ms);
	[DllImport("kernel32.dll")] static extern bool GetExitCodeProcess(IntPtr h, out uint code);
	[DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
	}
