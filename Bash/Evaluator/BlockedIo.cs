using System.Runtime.InteropServices;

namespace Bash.Evaluator;

/// <summary>
/// The builtins that are waiting for input (or for room in a pipe) now, so an interrupt ends the wait itself. A builtin runs
/// on a thread of this process, which nothing can kill: `timeout` and Ctrl+C set its shell's flag, which it sees at its next
/// read, and one already waiting never got there (`sleep 60 | timeout 2 cat` took 60 s; bugs list 54, 2026-12-25).
/// Every wait registers here first and only then looks at the flag; <see cref="Wake"/> is called after the flag is set: so
/// either the wait sees the flag, or Wake sees the wait. A wait in an in-process pipe is woken by its monitor, one inside
/// Windows (a pipe, a device, the console) by CancelSynchronousIo. A wait ended so throws <see cref="StoppedException"/>.
/// </summary>
public static class BlockedIo
	{
	private sealed class Wait
		{
		public required Func<bool> Interrupted;
		public object? Monitor;   // an in-process pipe's lock
		public IntPtr Thread;     // the thread inside a Windows read, when Monitor is null
		}

	private static readonly object s_gate = new();
	private static readonly List<Wait> s_waits = [];
	private const int WakeBudgetMs = 2000;

	/// <summary>Run a read that may wait inside Windows. Outside a builtin (no <see cref="ConsoleMux.Interrupted"/>) it is
	/// just run.</summary>
	public static T Read<T, TArg>(TArg arg, Func<TArg, T> read)
		{
		if (ConsoleMux.Interrupted is not { } interrupted) return read(arg);
		var wait = new Wait { Interrupted = interrupted, Thread = CurrentThread() };
		lock (s_gate) s_waits.Add(wait);
		try
			{
			ConsoleMux.StopIfInterrupted();
			return read(arg);
			}
		catch (Exception ex) when (ex is not StoppedException && interrupted()) { throw new StoppedException(); }   // cancelled
		finally { lock (s_gate) { s_waits.Remove(wait); Monitor.PulseAll(s_gate); } }
		}

	/// <summary>Wait on <paramref name="monitor"/>, which this thread holds, until <paramref name="ready"/>.</summary>
	public static void WaitOn(object monitor, Func<bool> ready)
		{
		if (ConsoleMux.Interrupted is not { } interrupted)
			{
			while (!ready()) Monitor.Wait(monitor);
			return;
			}
		var wait = new Wait { Interrupted = interrupted, Monitor = monitor };
		lock (s_gate) s_waits.Add(wait);
		try
			{
			while (!ready())
				{
				ConsoleMux.StopIfInterrupted();
				Monitor.Wait(monitor);
				}
			}
		finally { lock (s_gate) s_waits.Remove(wait); }
		}

	/// <summary>End the waits of every builtin whose shell is now interrupted.</summary>
	public static void Wake()
		{
		List<object>? monitors = null;
		lock (s_gate)
			{
			foreach (var w in s_waits)
				if (w.Monitor is not null && w.Interrupted()) (monitors ??= []).Add(w.Monitor);
			}
		// outside the lock: a waiter holds its pipe's lock while it registers here
		if (monitors is not null)
			foreach (var m in monitors) lock (m) Monitor.PulseAll(m);
		// Cancelled under the lock: a registered thread cannot leave its read, and go on to a write, meanwhile. It may not
		// have entered the read yet (nothing to cancel): asked again until it has gone, for a device whose driver ignores
		// the cancel no longer than the budget.
		lock (s_gate)
			{
			long deadline = Environment.TickCount64 + WakeBudgetMs;
			while (true)
				{
				bool any = false;
				foreach (var w in s_waits)
					if (w.Monitor is null && w.Interrupted()) { any = true; CancelSynchronousIo(w.Thread); }
				if (!any || Environment.TickCount64 >= deadline) return;
				Monitor.Wait(s_gate, 5);
				}
			}
		}

	[ThreadStatic] private static ThreadHandle? t_thread;
	private static IntPtr CurrentThread() => (t_thread ??= new ThreadHandle()).Handle;

	/// <summary>The calling thread's real handle, closed when the thread's statics go.</summary>
	private sealed class ThreadHandle
		{
		private const uint THREAD_TERMINATE = 0x0001;   // what CancelSynchronousIo asks for
		public readonly IntPtr Handle = OpenThread(THREAD_TERMINATE, false, GetCurrentThreadId());
		~ThreadHandle() { if (Handle != IntPtr.Zero) CloseHandle(Handle); }
		}

	[DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
	[DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr OpenThread(uint access, bool inherit, uint id);
	[DllImport("kernel32.dll")] private static extern bool CancelSynchronousIo(IntPtr thread);
	[DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr h);
	}

/// <summary>This process's own stdin as bytes, a read of which an interrupt can end (<see cref="BlockedIo"/>).</summary>
public sealed class StdinStream : Stream
	{
	private readonly Stream _inner = Console.OpenStandardInput();
	public override bool CanRead => true;
	public override bool CanSeek => false;
	public override bool CanWrite => false;
	public override long Length => throw new NotSupportedException();
	public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
	public override int Read(byte[] buffer, int offset, int count) =>
		BlockedIo.Read((_inner, buffer, offset, count), static a => a._inner.Read(a.buffer, a.offset, a.count));
	public override void Flush() { }
	public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
	public override void SetLength(long value) => throw new NotSupportedException();
	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	}

/// <summary>A device or a named pipe opened for reading: still a FileStream (its handle is what a child is given), a read of
/// which an interrupt can end (<see cref="BlockedIo"/>). Unbuffered: a read asks for no more than its caller did.</summary>
public sealed class DeviceStream : FileStream
	{
	public DeviceStream(string path, FileShare share) : base(path, FileMode.Open, FileAccess.Read, share, 0) { }
	public DeviceStream(Microsoft.Win32.SafeHandles.SafeFileHandle handle) : base(handle, FileAccess.Read, 0) { }

	/// <summary>`//./COM3`, `//./pipe/x`: a name in Windows' device namespace.</summary>
	public static bool Is(string path) =>
		path.Length > 4 && path[0] is '/' or '\\' && path[1] is '/' or '\\' && path[2] == '.' && path[3] is '/' or '\\';

	public override int Read(byte[] buffer, int offset, int count) =>
		BlockedIo.Read((self: this, buffer, offset, count), static a => a.self.ReadNow(a.buffer, a.offset, a.count));
	public override int Read(Span<byte> buffer)
		{
		var a = new byte[buffer.Length];
		int n = Read(a, 0, a.Length);
		a.AsSpan(0, n).CopyTo(buffer);
		return n;
		}
	/// <summary>FileStream copies through its own reads, past the one above.</summary>
	public override void CopyTo(Stream destination, int bufferSize)
		{
		var block = new byte[bufferSize];
		for (int n; (n = Read(block, 0, block.Length)) > 0; ) destination.Write(block, 0, n);
		}
	private int ReadNow(byte[] buffer, int offset, int count) => base.Read(buffer, offset, count);
	}
