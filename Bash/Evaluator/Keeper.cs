using System.Runtime.InteropServices;

namespace Bash.Evaluator;

/// <summary>
/// The session's keeper (DECISIONS 2026-12-19 "RULED: the session's first Bash call starts the keeper, tied to
/// claude.exe"): one hidden console per parent process (Claude Code's claude.exe), set to 65001 and shared by every
/// console-less C#Bash that parent starts, so their programs inherit it: UTF-8, no window, and no console host to start
/// on each call. The first such C#Bash starts it (a mode of Bash.exe, <see cref="Run"/>); the rest find it through a
/// named shared-memory object keyed by the parent's process id and start time, which the keeper owns, so it goes when the
/// keeper does. Any failure leaves the shell as it was: it gives its first program a hidden console of its own.
/// </summary>
public static class Keeper
	{
	/// <summary>The keeper mode's option (DRAFT: the name is the architect's to confirm).</summary>
	public const string Option = "--keeper";
	private const string Prefix = @"Local\csharpbash-keeper-";
	private const int ReadyBudgetMs = 2000;

	/// <summary>Attach this console-less shell to its parent's keeper, starting the keeper if there is none. True when
	/// attached.</summary>
	public static bool TryAttach()
		{
		try
			{
			var key = ParentKey(out uint ppid);
			if (key is null) return false;
			if (AttachPublished(key)) return true;
			using var gate = new Mutex(false, Prefix + "lock-" + key);
			try { gate.WaitOne(ReadyBudgetMs); } catch (AbandonedMutexException) { }
			try
				{
				if (AttachPublished(key)) return true;   // another call started it meanwhile
				using var ready = new EventWaitHandle(false, EventResetMode.ManualReset, Prefix + "ready-" + key);
				if (!StartKeeper(ppid, key)) return false;
				return ready.WaitOne(ReadyBudgetMs) && AttachPublished(key);
				}
			finally { gate.ReleaseMutex(); }
			}
		catch { return false; }   // best effort: without a keeper the shell gives its first program a console of its own
		}

	/// <summary>The keeper: `Bash.exe --keeper PPID KEY`, started with a hidden console of its own. It sets 65001,
	/// publishes its id under KEY, says it is ready, and holds the console until process PPID ends.</summary>
	public static int Run(string[] args)
		{
		if (args.Length != 3 || !uint.TryParse(args[1], out uint ppid)) return 2;
		string key = args[2];
		var parent = OpenProcess(SYNCHRONIZE | PROCESS_QUERY_LIMITED_INFORMATION, false, ppid);
		if (parent == IntPtr.Zero || KeyOf(parent, ppid) != key) return 1;   // that process is gone, or its id was reused
		SetConsoleCP(65001);
		SetConsoleOutputCP(65001);
		var map = CreateFileMappingW(new IntPtr(-1), IntPtr.Zero, PAGE_READWRITE, 0, 4, Prefix + key);
		if (map == IntPtr.Zero) return 1;
		var view = MapViewOfFile(map, FILE_MAP_WRITE, 0, 0, 4);
		if (view == IntPtr.Zero) return 1;
		Marshal.WriteInt32(view, Environment.ProcessId);
		try { using var ready = EventWaitHandle.OpenExisting(Prefix + "ready-" + key); ready.Set(); }
		catch (WaitHandleCannotBeOpenedException) { }
		WaitForSingleObject(parent, INFINITE);
		return 0;
		}

	private static bool AttachPublished(string key)
		{
		var map = OpenFileMappingW(FILE_MAP_READ, false, Prefix + key);
		if (map == IntPtr.Zero) return false;
		try
			{
			var view = MapViewOfFile(map, FILE_MAP_READ, 0, 0, 4);
			if (view == IntPtr.Zero) return false;
			uint pid = (uint)Marshal.ReadInt32(view);
			UnmapViewOfFile(view);
			return pid != 0 && AttachConsole(pid);
			}
		finally { CloseHandle(map); }
		}

	private static bool StartKeeper(uint ppid, string key)
		{
		var si = new STARTUPINFOW { cb = Marshal.SizeOf<STARTUPINFOW>() };
		string cmd = $"\"{Environment.ProcessPath}\" {Option} {ppid} {key}";
		// out of this shell's job when it is in one, so a call that ends does not take the keeper with it; in the system
		// folder, not this call's: a process holds its current folder open, and the keeper outlives the call (the call's
		// `cd "$(mktemp -d)"; ...; rm -rf` could not remove the folder: three suite cases, 2026-12-19)
		foreach (uint flags in new[] { CREATE_NO_WINDOW | CREATE_BREAKAWAY_FROM_JOB, CREATE_NO_WINDOW })
			if (CreateProcessW(null, cmd, IntPtr.Zero, IntPtr.Zero, false, flags, IntPtr.Zero, Environment.SystemDirectory, ref si, out var pi))
				{ CloseHandle(pi.hThread); CloseHandle(pi.hProcess); return true; }
		return false;
		}

	/// <summary>The parent's process id and start time ("PPID-TICKS"), or null.</summary>
	private static string? ParentKey(out uint ppid)
		{
		ppid = 0;
		if (NtQueryInformationProcess(new IntPtr(-1), 0, out var pbi, Marshal.SizeOf<PROCESS_BASIC_INFORMATION>(), out _) != 0) return null;
		ppid = (uint)pbi.InheritedFromUniqueProcessId;
		var h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, ppid);
		if (h == IntPtr.Zero) return null;
		try { return KeyOf(h, ppid); } finally { CloseHandle(h); }
		}

	private static string? KeyOf(IntPtr process, uint pid) =>
		GetProcessTimes(process, out long created, out _, out _, out _) ? $"{pid}-{created}" : null;

	private const uint SYNCHRONIZE = 0x00100000, PROCESS_QUERY_LIMITED_INFORMATION = 0x1000, INFINITE = 0xFFFFFFFF;
	private const uint PAGE_READWRITE = 0x04, FILE_MAP_READ = 0x0004, FILE_MAP_WRITE = 0x0002;
	private const uint CREATE_NO_WINDOW = 0x08000000, CREATE_BREAKAWAY_FROM_JOB = 0x01000000;

	[StructLayout(LayoutKind.Sequential)]
	private struct PROCESS_BASIC_INFORMATION { public IntPtr ExitStatus, PebBaseAddress, AffinityMask, BasePriority, UniqueProcessId, InheritedFromUniqueProcessId; }
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct STARTUPINFOW { public int cb; public string? lpReserved, lpDesktop, lpTitle; public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags; public short wShowWindow, cbReserved2; public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError; }
	[StructLayout(LayoutKind.Sequential)]
	private struct PROCESS_INFORMATION { public IntPtr hProcess, hThread; public uint dwProcessId, dwThreadId; }

	[DllImport("ntdll.dll")] private static extern int NtQueryInformationProcess(IntPtr process, int cls, out PROCESS_BASIC_INFORMATION info, int size, out int returned);
	[DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
	[DllImport("kernel32.dll")] private static extern bool GetProcessTimes(IntPtr process, out long created, out long exited, out long kernel, out long user);
	[DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr h);
	[DllImport("kernel32.dll")] private static extern uint WaitForSingleObject(IntPtr h, uint ms);
	[DllImport("kernel32.dll", SetLastError = true)] private static extern bool AttachConsole(uint pid);
	[DllImport("kernel32.dll")] private static extern bool SetConsoleCP(uint cp);
	[DllImport("kernel32.dll")] private static extern bool SetConsoleOutputCP(uint cp);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr CreateFileMappingW(IntPtr file, IntPtr attrs, uint protect, uint sizeHigh, uint sizeLow, string name);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr OpenFileMappingW(uint access, bool inherit, string name);
	[DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr MapViewOfFile(IntPtr map, uint access, uint offHigh, uint offLow, nuint bytes);
	[DllImport("kernel32.dll")] private static extern bool UnmapViewOfFile(IntPtr view);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern bool CreateProcessW(string? app, string cmd, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string? dir, ref STARTUPINFOW si, out PROCESS_INFORMATION pi);
	}
