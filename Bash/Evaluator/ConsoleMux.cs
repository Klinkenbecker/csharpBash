using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Bash.Evaluator;

/// <summary>
/// Per-thread console streams. The builtins all write to <c>Console.Out</c> / read
/// <c>Console.In</c>; the process-global Console cannot serve concurrent pipeline stages, so
/// the real Console writers are replaced once with multiplexers that dispatch to a
/// thread-static slot (null = the real stream). Redirects, captures and pipeline stages set
/// the slot for their thread; the builtins need no changes. Child threads inherit their
/// parent's slots through <see cref="Capture"/>/<see cref="Apply"/>.
///
/// The multiplexers are installed *unsynchronized* (bypassing Console.SetOut's
/// SyncTextWriter wrapper via reflection when possible): a global lock would let a stage
/// blocked on a full pipe stall every other stage's output — a deadlock, not a slowdown.
/// Each target writer is locked individually instead.
/// </summary>
public static class ConsoleMux
	{
	private static TextWriter _realOut = null!;
	private static TextWriter _realErr = null!;
	private static TextReader _realIn  = null!;
	private static bool _installed;

	[ThreadStatic] private static TextWriter? _out;
	[ThreadStatic] private static TextWriter? _err;
	[ThreadStatic] private static TextReader? _in;

	/// <summary>Raw byte sink mirroring the thread's stdout (a file or pipe), for byte-faithful builtins.</summary>
	[ThreadStatic] public static Stream? Raw;
	/// <summary>True while a `$( )` capture is in effect on this thread (byte builtins write text).</summary>
	[ThreadStatic] public static bool Capturing;
	/// <summary>Whether the running builtin's shell is interrupted (Evaluator.Interrupted, set by Builtins.Dispatch): an
	/// in-process pipe asks at each read, so `timeout` and Ctrl+C stop a builtin reading an endless pipe
	/// (<see cref="StopIfInterrupted"/>). It only asks: the interrupt stays pending for the shell.</summary>
	[ThreadStatic] public static Func<bool>? Interrupted;
	[ThreadStatic] private static int t_ticks;
	/// <summary>Ends the running builtin quietly when its shell is interrupted: <see cref="StoppedException"/>, which the
	/// builtins pass on as they pass on a broken pipe. Their own `catch (Exception)` printed "wc: -: Interrupted" when this
	/// threw the shell's InterruptException, and CheckInterrupt would have cleared a Ctrl+C a builtin then swallowed.</summary>
	public static void StopIfInterrupted() { if (Interrupted?.Invoke() == true) throw new StoppedException(); }
	/// <summary>A pass of a long in-process loop with no reads of its own (sed's branch loop, jq's range): every 1024th
	/// asks (<see cref="StopIfInterrupted"/>).</summary>
	public static void Tick() { if ((++t_ticks & 0x3FF) == 0) StopIfInterrupted(); }
	/// <summary>Pipeline pipe ends for this thread's stage, handed to external children directly.</summary>
	[ThreadStatic] public static Stream? PipeIn;
	[ThreadStatic] public static Stream? PipeOut;
	/// <summary>Raw byte view of the thread's CURRENT stdin (a pipe or a `&lt; file`), for byte-faithful
	/// builtins; null when stdin is text (here-doc/here-string) or the console. Set wherever
	/// <see cref="SetIn"/> installs a new stdin. Until 2026-09-11 every stdin byte went through the
	/// UTF-8 text reader and each invalid byte came out as U+FFFD (three bytes) — binary data
	/// through `&lt;` or `|` was silently corrupted (installer-79's report).</summary>
	[ThreadStatic] public static Stream? RawIn;

	public static void Install()
		{
		if (_installed) return;
		_realOut = Console.Out;
		_realErr = Console.Error;
		// a redirected stdin (a pipe, a file) gets LF-only lines by block scan; a console stays as is
		_realIn  = Console.IsInputRedirected ? new LfReader(new StdinStream()) { Handle = ChildLauncher.StdHandle(0) } : Console.In;
		if (_realIn is LfReader) AppDomain.CurrentDomain.ProcessExit += (_, _) => GiveBackStdin();
		var mo = new MuxWriter(false);
		var me = new MuxWriter(true);
		var mi = new MuxReader();
		Console.SetOut(mo);   if (!ReferenceEquals(Console.Out, mo))   SetField("s_out", mo);
		Console.SetError(me); if (!ReferenceEquals(Console.Error, me)) SetField("s_error", me);
		Console.SetIn(mi);    if (!ReferenceEquals(Console.In, mi))    SetField("s_in", mi);
		_installed = true;
		}

	/// <summary>At exit, when this shell's stdin is a FILE: what its reader read ahead and did not use
	/// goes back (the file offset is moved back over it), so the shell that started us reads on from
	/// there, as bash's `read` seeks back on a seekable stdin. `while read -r x; do bash -c 'read -r y';
	/// done < f` lost the rest of f to the child's read-ahead until 2026-10-10.</summary>
	private static void GiveBackStdin()
		{
		try
			{
			if (_realIn is not LfReader lf) return;
			var std = ChildLauncher.StdHandle(0);
			if (!ChildLauncher.IsDiskFile(std)) return;
			var pending = lf.TakeBuffered();
			if (pending.Length == 0) return;
			using var h = new Microsoft.Win32.SafeHandles.SafeFileHandle(std, ownsHandle: false);
			ChildLauncher.SeekHandle(h, -ShellEncoding.Utf8.GetByteCount(pending), fromCurrent: true);
			}
		catch { }   // at exit: nothing to report to
		}

	private static void SetField(string name, object value)
		{
		try
			{
			var f = typeof(Console).GetField(name, BindingFlags.NonPublic | BindingFlags.Static);
			f?.SetValue(null, value);
			}
		catch { /* keep the synchronized wrapper: functional, with a cross-stage stall risk */ }
		}

	public static TextWriter Out => _out ?? _realOut ?? Console.Out;
	public static TextWriter Err => _err ?? _realErr ?? Console.Error;
	public static TextReader In  => _in  ?? _realIn  ?? Console.In;

	public static TextWriter? OutSlot => _out;
	public static TextWriter? ErrSlot => _err;
	public static TextReader? InSlot  => _in;
	public static bool OutSwapped => _out is not null;
	public static bool ErrSwapped => _err is not null;
	public static bool InSwapped  => _in  is not null;

	public static void SetOut(TextWriter? w) { _out = w; OutDirty = true; }   // the writer left may hold output
	public static void SetErr(TextWriter? w) => _err = w;
	public static void SetIn(TextReader? r)  => _in  = r;

	public static TextWriter RealOut => _realOut ?? Console.Out;
	/// <summary>True when the process stdout is redirected and so buffered (Program.cs; Builtins.FlushBuffered writes it).</summary>
	public static bool RealOutBuffered;
	/// <summary>Something was written to this thread's stdout since Builtins.FlushBuffered last wrote it out, or the
	/// thread's stdout changed: a flush is due. Without it every builtin flushed an empty writer (~60 ns: `func` +6%,
	/// `loop_big` +8% in the benchmark, 2026-10-28).</summary>
	[ThreadStatic] public static bool OutDirty;

	/// <summary>The thread's whole stdio state, for handing to a child thread.</summary>
	public readonly record struct State(TextWriter? Out, TextWriter? Err, TextReader? In, Stream? Raw, bool Capturing, Stream? PipeIn, Stream? PipeOut, Stream? RawIn);

	public static State Capture() => new(_out, _err, _in, Raw, Capturing, PipeIn, PipeOut, RawIn);

	public static void Apply(State s)
		{
		_out = s.Out; _err = s.Err; _in = s.In; OutDirty = true;
		Raw = s.Raw; Capturing = s.Capturing; PipeIn = s.PipeIn; PipeOut = s.PipeOut; RawIn = s.RawIn;
		}

	// ── the multiplexers ──────────────────────────────────────────────────────

	/// <summary>Console.Out / Console.Error for every thread. stderr is never left buffered, as GNU's: after each write
	/// to it the writer it points at is flushed. Where `2>&1` points it at a buffered stdout (a file, a pipe, the process's
	/// own: 2026-10-28) that writes stdout's earlier text and then the message, in order, before any later raw-byte or
	/// descriptor output (strings' "No such file", the shell's "Bad file descriptor" came out late without it).</summary>
	private sealed class MuxWriter(bool isErr) : TextWriter
		{
		private TextWriter T => isErr ? Err : Out;
		private void Done(TextWriter t) { if (isErr) t.Flush(); else OutDirty = true; }
		public override Encoding Encoding => T.Encoding;
		public override IFormatProvider FormatProvider => T.FormatProvider;
		[AllowNull]
		public override string NewLine { get => T.NewLine; set { var t = T; lock (t) t.NewLine = value ?? "\n"; } }
		public override void Write(char value) { var t = T; lock (t) { t.Write(value); Done(t); } }
		public override void Write(char[] buffer, int index, int count) { var t = T; lock (t) { t.Write(buffer, index, count); Done(t); } }
		public override void Write(ReadOnlySpan<char> buffer) { var t = T; lock (t) { t.Write(buffer); Done(t); } }
		public override void Write(string? value) { var t = T; lock (t) { t.Write(value); Done(t); } }
		public override void WriteLine() { var t = T; lock (t) { t.WriteLine(); Done(t); } }
		public override void WriteLine(string? value) { var t = T; lock (t) { t.WriteLine(value); Done(t); } }
		public override void WriteLine(ReadOnlySpan<char> buffer) { var t = T; lock (t) { t.WriteLine(buffer); Done(t); } }
		public override void Flush() { var t = T; lock (t) t.Flush(); }
		}

	private sealed class MuxReader : TextReader
		{
		private TextReader T => In;
		// the console itself is read inside Windows: a wait there is ended through BlockedIo; a redirected stdin's own stream
		// (StdinStream) does so itself
		private static TResult Ask<TResult>(TextReader t, Func<TextReader, TResult> read) =>
			ReferenceEquals(t, _realIn) && t is not LfReader ? BlockedIo.Read(t, read) : read(t);
		public override int Peek() => Ask(T, static t => t.Peek());
		public override int Read() => Ask(T, static t => t.Read());
		public override int Read(char[] buffer, int index, int count) => Ask(T, t => t.Read(buffer, index, count));
		public override int Read(Span<char> buffer) => T.Read(buffer);
		public override int ReadBlock(char[] buffer, int index, int count) => T.ReadBlock(buffer, index, count);
		public override string? ReadLine() => Ask(T, static t => t.ReadLine());
		public override string ReadToEnd() => Ask(T, static t => t.ReadToEnd());
		}
	}

/// <summary>Thrown to a writer whose reader has gone away — bash's SIGPIPE.</summary>
public class BrokenPipeException(string message = "Broken pipe") : IOException(message);

/// <summary>A builtin stopped because its shell was interrupted (`timeout`, Ctrl+C) while it read a pipe or looped
/// (ConsoleMux.StopIfInterrupted): a broken pipe to every catch, so it ends as quietly; the interrupt stays pending.</summary>
public sealed class StoppedException() : BrokenPipeException("Interrupted");

// ── a descriptor closed or open the other way (bash's EBADF) ─────────────────────────────────────────────────────
// `0<&-`, `0> f`, `0>&1` leave stdin unreadable; `>&-`, `1<&-`, `1< f` leave stdout unwritable. In bash a read or
// write there fails "Bad file descriptor"; C#Bash read such a stdin as empty and wrote such a stdout as usual or
// nowhere (KNOWN_ISSUES 2026-11-16). A program C#Bash starts gets NUL there, as Windows has no closed descriptor.

/// <summary>A write to an unwritable stdout. A BrokenPipeException, so every path that carries a broken pipe out of a
/// builtin carries it to Builtins.TryExecute, which reports "NAME: write error: Bad file descriptor", status 1.</summary>
public sealed class BadDescriptorWriteException() : BrokenPipeException("Bad file descriptor");

/// <summary>A read from an unreadable stdin: an ordinary I/O error, which each tool reports as it reports a file's.</summary>
public sealed class BadDescriptorReadException() : IOException("Bad file descriptor");

/// <summary>The byte view of an unreadable stdin or an unwritable stdout.</summary>
public sealed class BadDescriptorStream(bool forWrite) : Stream
	{
	public bool ForWrite => forWrite;
	public override bool CanRead  => !forWrite;   // it can be asked, and fails
	public override bool CanWrite => forWrite;
	public override bool CanSeek  => false;
	public override long Length   => throw new NotSupportedException();
	public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
	public override int  Read(byte[] buffer, int offset, int count) => throw new BadDescriptorReadException();
	public override void Write(byte[] buffer, int offset, int count) => throw new BadDescriptorWriteException();
	public override void Flush() { }
	public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
	public override void SetLength(long value) => throw new NotSupportedException();
	}

/// <summary>The text view of an unreadable stdin.</summary>
public sealed class BadDescriptorReader : TextReader
	{
	public override int     Peek() => throw new BadDescriptorReadException();
	public override int     Read() => throw new BadDescriptorReadException();
	public override int     Read(char[] buffer, int index, int count) => throw new BadDescriptorReadException();
	public override string? ReadLine() => throw new BadDescriptorReadException();
	public override string  ReadToEnd() => throw new BadDescriptorReadException();
	}

/// <summary>The text view of an unwritable stdout, or (<paramref name="silent"/>) of an unwritable stderr, where a
/// message is lost as bash loses it. A copy onto the other descriptor (`1>&2`, `2>&1`) takes the other kind: `echo hi
/// 2< f >&2` fails as bash's does, and `echo hi >&- 2>&1` loses its message instead of failing on it.</summary>
public sealed class BadDescriptorWriter(bool silent = false) : TextWriter
	{
	public bool Silent => silent;
	public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;
	public override void Write(char value) { if (!silent) throw new BadDescriptorWriteException(); }
	public override void Write(string? value) { if (!silent && !string.IsNullOrEmpty(value)) throw new BadDescriptorWriteException(); }
	public override void Write(char[] buffer, int index, int count) { if (!silent && count > 0) throw new BadDescriptorWriteException(); }
	public override void Flush() { }
	}

/// <summary>
/// An in-memory pipe between two pipeline stages: a bounded byte queue with blocking
/// writes (back-pressure), blocking reads, EOF on writer close, and a
/// <see cref="BrokenPipeException"/> to the writer once the reader has closed — so a
/// producer stops when its consumer exits early (`yes | head`).
/// </summary>
/// <summary>A here-document's or here-string's text as stdin. Its UTF-8 size, counted only when asked, decides whether
/// test sees /dev/stdin as a pipe or a file (bash 5.1: a pipe up to its 65,536-byte capacity). It reads as a
/// StringReader until a native child needs it as stdin; then the rest becomes a C#Bash pipe (<see cref="AsPipe"/>),
/// fed to the child with the stdin give-back, so what the child does not read is read next here, as a bash child
/// shares the document's pipe (bugs list 18, wombat-3a, 2026-11-27: in `while read ...; do ext; done &lt;&lt; EOF` the
/// first ext took the whole rest, and the loop ran once). Every context reading it, a `$( )` included, holds this one
/// object, so all of them see what the child left.</summary>
public sealed class HereDocReader(string text) : TextReader
	{
	private TextReader _inner = new StringReader(text);
	private PipeBuffer? _pipe;

	public long Bytes => ShellEncoding.Utf8.GetByteCount(text);

	/// <summary>The rest of the document as a C#Bash pipe, made once (its writing end closed: it is all there).</summary>
	public PipeBuffer AsPipe()
		{
		if (_pipe is not null) return _pipe;
		var rest = ShellEncoding.Utf8.GetBytes(_inner.ReadToEnd());
		var p = new PipeBuffer(Math.Max(1 << 20, rest.Length + 1));
		if (rest.Length > 0) p.WriteEnd.Write(rest, 0, rest.Length);
		p.WriteEnd.Dispose();
		_inner = new LfReader(p.ReadEnd);
		return _pipe = p;
		}

	/// <summary>What this reader's own LfReader read ahead and nobody consumed (after <see cref="AsPipe"/>), taken.</summary>
	public string? TakeBuffered() => (_inner as LfReader)?.TakeBuffered();

	public override int Peek() => _inner.Peek();
	public override int Read() => _inner.Read();
	public override int Read(char[] buffer, int index, int count) => _inner.Read(buffer, index, count);
	public override int Read(Span<char> buffer) => _inner.Read(buffer);
	public override string? ReadLine() => _inner.ReadLine();
	public override string ReadToEnd() => _inner.ReadToEnd();
	}

public sealed class PipeBuffer
	{
	private readonly object _lock = new();
	private readonly Queue<byte[]> _chunks = new();
	private int _size, _readOffset;
	private bool _writeClosed, _readClosed;
	private readonly int _capacity;

	public PipeBuffer(int capacity = 1 << 20)
		{
		_capacity = capacity;
		WriteEnd = new WriteStream(this);
		ReadEnd  = new ReadStream(this);
		}

	public Stream WriteEnd { get; }
	public Stream ReadEnd  { get; }

	private void Write(byte[] buffer, int offset, int count)
		{
		if (count <= 0) return;
		lock (_lock)
			{
			if (_readClosed) throw new BrokenPipeException();
			if (_size >= _capacity && !_readClosed) BlockedIo.WaitOn(_lock, () => _size < _capacity || _readClosed);
			if (_readClosed) throw new BrokenPipeException();
			var copy = new byte[count];
			Buffer.BlockCopy(buffer, offset, copy, 0, count);
			_chunks.Enqueue(copy);
			_size += count;
			Monitor.PulseAll(_lock);
			}
		}

	private int Read(byte[] buffer, int offset, int count)
		{
		ConsoleMux.StopIfInterrupted();   // ends the reading builtin when its shell is interrupted (timeout, Ctrl+C)
		lock (_lock)
			{
			if (_chunks.Count == 0 && !_writeClosed) BlockedIo.WaitOn(_lock, () => _chunks.Count > 0 || _writeClosed);
			if (_chunks.Count == 0) return 0;
			var head = _chunks.Peek();
			int avail = head.Length - _readOffset;
			int n = Math.Min(avail, count);
			Buffer.BlockCopy(head, _readOffset, buffer, offset, n);
			_readOffset += n;
			_size -= n;
			if (_readOffset >= head.Length) { _chunks.Dequeue(); _readOffset = 0; }
			Monitor.PulseAll(_lock);
			return n;
			}
		}

	// the stdin give-back (2026-11-05): a read a native child's feeder can be stopped in, and bytes put back at the front
	/// <summary>As Read, but -1 at once when <paramref name="stop"/> is cancelled (woken by Monitor, no polling).</summary>
	public int Read(byte[] buffer, int offset, int count, CancellationToken stop)
		{
		using var reg = stop.Register(() => { lock (_lock) Monitor.PulseAll(_lock); });
		lock (_lock)
			{
			while (_chunks.Count == 0 && !_writeClosed && !stop.IsCancellationRequested) Monitor.Wait(_lock);
			if (stop.IsCancellationRequested) return -1;
			if (_chunks.Count == 0) return 0;
			var head = _chunks.Peek();
			int n = Math.Min(head.Length - _readOffset, count);
			Buffer.BlockCopy(head, _readOffset, buffer, offset, n);
			_readOffset += n;
			_size -= n;
			if (_readOffset >= head.Length) { _chunks.Dequeue(); _readOffset = 0; }
			Monitor.PulseAll(_lock);
			return n;
			}
		}

	/// <summary>Put <paramref name="data"/> back in front of everything unread (what a native child did not read).</summary>
	public void Unread(byte[] data)
		{
		if (data.Length == 0) return;
		lock (_lock)
			{
			if (_readClosed) return;
			var rest = new List<byte[]> { data };
			if (_chunks.Count > 0 && _readOffset > 0) { var head = _chunks.Dequeue(); rest.Add(head[_readOffset..]); _readOffset = 0; }
			rest.AddRange(_chunks);
			_chunks.Clear();
			foreach (var c in rest) _chunks.Enqueue(c);
			_size += data.Length;
			Monitor.PulseAll(_lock);
			}
		}

	/// <summary>The pipe behind a read end, or null for any other stream.</summary>
	public static PipeBuffer? Of(Stream s) => s is ReadStream r ? r.Owner : null;
	/// <summary>For `read -t 0`: a read would return without waiting (bytes are queued, or the writer closed).</summary>
	public bool Readable { get { lock (_lock) return _chunks.Count > 0 || _writeClosed; } }

	public void CloseWrite() { lock (_lock) { _writeClosed = true; Monitor.PulseAll(_lock); } }
	public void CloseRead()  { lock (_lock) { _readClosed = true; _chunks.Clear(); _size = 0; _readOffset = 0; Monitor.PulseAll(_lock); } }
	public bool ReadClosed  { get { lock (_lock) return _readClosed; } }

	/// <summary>True for either end of a PipeBuffer: test's -p of /dev/fd/N (a C#Bash pipe is a pipe).</summary>
	public static bool IsEnd(Stream s) => s is ReadStream or WriteStream;

	private sealed class WriteStream(PipeBuffer p) : Stream
		{
		public override bool CanRead => false;
		public override bool CanSeek => false;
		public override bool CanWrite => true;
		public override long Length => throw new NotSupportedException();
		public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
		public override void Flush() { }
		public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
		public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
		public override void SetLength(long value) => throw new NotSupportedException();
		public override void Write(byte[] buffer, int offset, int count) => p.Write(buffer, offset, count);
		public override void Write(ReadOnlySpan<byte> buffer) { var a = buffer.ToArray(); p.Write(a, 0, a.Length); }
		protected override void Dispose(bool disposing) { p.CloseWrite(); base.Dispose(disposing); }
		}

	private sealed class ReadStream(PipeBuffer p) : Stream
		{
		public PipeBuffer Owner => p;   // the stdin give-back: the pipe a stage reads
		public override bool CanRead => true;
		public override bool CanSeek => false;
		public override bool CanWrite => false;
		public override long Length => throw new NotSupportedException();
		public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
		public override void Flush() { }
		public override int Read(byte[] buffer, int offset, int count) => p.Read(buffer, offset, count);
		public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
		public override void SetLength(long value) => throw new NotSupportedException();
		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
		protected override void Dispose(bool disposing) { p.CloseRead(); base.Dispose(disposing); }
		}
	}

/// <summary>
/// A Windows job object with KILL_ON_JOB_CLOSE: every child process is assigned to it, so
/// when this shell dies — including being killed by its host on a timeout — its children
/// die with it instead of lingering. Best effort: assignment failures are ignored.
/// </summary>
public static class ChildJobs
	{
	private static IntPtr _job;
	private static bool _tried;

	[StructLayout(LayoutKind.Sequential)]
	private struct JobObjectBasicLimitInformation
		{
		public long PerProcessUserTimeLimit, PerJobUserTimeLimit;
		public uint LimitFlags;
		public UIntPtr MinimumWorkingSetSize, MaximumWorkingSetSize;
		public uint ActiveProcessLimit;
		public UIntPtr Affinity;
		public uint PriorityClass, SchedulingClass;
		}

	[StructLayout(LayoutKind.Sequential)]
	private struct IoCounters
		{
		public ulong ReadOperationCount, WriteOperationCount, OtherOperationCount, ReadTransferCount, WriteTransferCount, OtherTransferCount;
		}

	[StructLayout(LayoutKind.Sequential)]
	private struct JobObjectExtendedLimitInformation
		{
		public JobObjectBasicLimitInformation BasicLimitInformation;
		public IoCounters IoInfo;
		public UIntPtr ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemoryUsed, PeakJobMemoryUsed;
		}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateJobObjectW(IntPtr lpJobAttributes, string? lpName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetInformationJobObject(IntPtr hJob, int jobObjectInformationClass, ref JobObjectExtendedLimitInformation lpJobObjectInformation, int cbJobObjectInformationLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AssignProcessToJobObject(IntPtr hJob, IntPtr hProcess);

	private const int JobObjectExtendedLimitInformationClass = 9;
	private const uint JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE = 0x2000, JOB_OBJECT_LIMIT_BREAKAWAY_OK = 0x800;
	private const uint JOB_OBJECT_LIMIT_PROCESS_TIME = 0x2, JOB_OBJECT_LIMIT_PROCESS_MEMORY = 0x100;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool QueryInformationJobObject(IntPtr hJob, int jobObjectInformationClass, out JobObjectExtendedLimitInformation lpJobObjectInformation, int cbJobObjectInformationLength, IntPtr lpReturnLength);

	/// <summary>One job per pair of `ulimit` values in use, nested in the shell's job: a child joins it after the shell's
	/// (a process may join a second job that becomes nested in its first, Windows 8 on). A detached program's job
	/// (<paramref name="ends"/> false) does not end with the shell, so the program outlives it and keeps its limits.</summary>
	private static readonly Dictionary<(ChildLimits, bool), IntPtr> _limitJobs = [];

	private static IntPtr LimitJob(ChildLimits limits, bool ends = true)
		{
		lock (_limitJobs)
			{
			if (_limitJobs.TryGetValue((limits, ends), out var have)) return have;
			var job = CreateJobObjectW(IntPtr.Zero, null);
			if (job == IntPtr.Zero) return job;
			var info = new JobObjectExtendedLimitInformation();
			uint flags = (ends ? JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE : 0) | JOB_OBJECT_LIMIT_BREAKAWAY_OK;
			if (limits.MemoryKb >= 0) { flags |= JOB_OBJECT_LIMIT_PROCESS_MEMORY; info.ProcessMemoryLimit = (UIntPtr)(ulong)(limits.MemoryKb * 1024); }
			if (limits.CpuSeconds >= 0) { flags |= JOB_OBJECT_LIMIT_PROCESS_TIME; info.BasicLimitInformation.PerProcessUserTimeLimit = limits.CpuSeconds * 10_000_000; }
			info.BasicLimitInformation.LimitFlags = flags;
			if (!SetInformationJobObject(job, JobObjectExtendedLimitInformationClass, ref info, Marshal.SizeOf<JobObjectExtendedLimitInformation>()))
				job = IntPtr.Zero;
			_limitJobs[(limits, ends)] = job;
			return job;
			}
		}

	/// <summary>The limits this process was started under: the per-process memory and CPU time of its own innermost job,
	/// as a C#Bash that ran `ulimit` set them. A nested C#Bash reads them so its `ulimit` shows them, it cannot raise
	/// them, and its detached programs keep them (ruled: DECISIONS 2026-12-03 "RULED (10)"). Read once, at the first need.</summary>
	public static ChildLimits Inherited => s_inherited ??= ReadInherited();
	private static ChildLimits? s_inherited;

	private static ChildLimits ReadInherited()
		{
		if (!OperatingSystem.IsWindows()) return ChildLimits.None;
		try
			{
			// a null handle: the calling process's job, the innermost one when jobs are nested; false when it has none
			if (!QueryInformationJobObject(IntPtr.Zero, JobObjectExtendedLimitInformationClass, out var info,
			                               Marshal.SizeOf<JobObjectExtendedLimitInformation>(), IntPtr.Zero))
				return ChildLimits.None;
			uint f = info.BasicLimitInformation.LimitFlags;
			return new ChildLimits(
				(f & JOB_OBJECT_LIMIT_PROCESS_MEMORY) != 0 ? (long)(info.ProcessMemoryLimit.ToUInt64() / 1024) : -1,
				(f & JOB_OBJECT_LIMIT_PROCESS_TIME) != 0 ? info.BasicLimitInformation.PerProcessUserTimeLimit / 10_000_000 : -1);
			}
		catch { return ChildLimits.None; }
		}

	/// <summary>A detached program (it outlives the shell, so it joins none of the shell's jobs) under `ulimit`: into a
	/// limit job that does not end with the shell, so it keeps the limits, as bash's descendants do.</summary>
	public static void AttachDetached(System.Diagnostics.Process proc, ChildLimits limits)
		{
		if (!limits.Any || !OperatingSystem.IsWindows()) return;
		var job = LimitJob(limits, ends: false);
		if (job != IntPtr.Zero) try { AssignProcessToJobObject(job, proc.Handle); } catch { }
		}

	private static void EnsureJob()
		{
		if (_tried) return;
		_tried = true;
		if (!OperatingSystem.IsWindows()) return;
		try
			{
			var job = CreateJobObjectW(IntPtr.Zero, null);
			if (job == IntPtr.Zero) return;
			var info = new JobObjectExtendedLimitInformation();
			// BREAKAWAY_OK: a detached child of a NESTED C#Bash (`bash -c 'server &'`) starts with
			// CREATE_BREAKAWAY_FROM_JOB, or it would inherit this job and die with this shell
			// (DECISIONS 2026-10-05). A child joins the job unless it asks to leave it.
			info.BasicLimitInformation.LimitFlags = JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE | JOB_OBJECT_LIMIT_BREAKAWAY_OK;
			if (!SetInformationJobObject(job, JobObjectExtendedLimitInformationClass, ref info, Marshal.SizeOf<JobObjectExtendedLimitInformation>()))
				return;
			_job = job;
			}
		catch { }
		}

	/// <summary>Put a freshly started child into the shell's job (no-op when unavailable), and into the job holding
	/// <paramref name="limits"/> when `ulimit` set any: per process, its committed memory (-v) and its CPU time (-t).</summary>
	public static void Attach(System.Diagnostics.Process proc, ChildLimits? limits = null)   // not `default`: (0, 0) is a limit
		{
		EnsureJob();
		if (_job == IntPtr.Zero) return;
		try { AssignProcessToJobObject(_job, proc.Handle); } catch { }
		if (limits is not { Any: true } set || set == Inherited) return;   // the inherited ones: held by its job already
		var job = LimitJob(set);
		if (job != IntPtr.Zero) try { AssignProcessToJobObject(job, proc.Handle); } catch { }
		}
	}

/// <summary>`ulimit`'s two limits for the programs a shell starts: memory in KiB (-v) and CPU seconds (-t); -1 is
/// unlimited. A value, so a subshell's copy is its own.</summary>
public readonly record struct ChildLimits(long MemoryKb, long CpuSeconds)
	{
	public static readonly ChildLimits None = new(-1, -1);
	public bool Any => MemoryKb >= 0 || CpuSeconds >= 0;
	}

/// <summary>
/// Claude Code starts the Bash tool's shell with NO console, and Windows gives each console
/// program such a process starts a NEW console of its own -- a visible window flashing up for
/// every external command. While the shell has no console, the child is started with
/// CreateNoWindow (a windowless console) and the shell attaches to that console, so every later
/// child inherits it at native cost. Once per shell. A lost race is harmless: that child was
/// still hidden, and the next start tries again. DECISIONS 2026-09-14.
/// </summary>
public static class HiddenConsole
	{
	private static readonly object _lock = new();

	[DllImport("kernel32.dll")] private static extern uint GetConsoleCP();
	[DllImport("kernel32.dll", SetLastError = true)] private static extern bool AttachConsole(uint pid);
	[DllImport("kernel32.dll")] private static extern bool SetConsoleCP(uint cp);
	[DllImport("kernel32.dll")] private static extern bool SetConsoleOutputCP(uint cp);

	// The new console accepts an attach ~17-23 ms after the child starts (spiked); before that
	// AttachConsole fails with error 6. The bound only matters for a child that never has a
	// console (a GUI program), which fails the same way until it runs out.
	private const int AttachBudgetMs = 100;

	/// <summary>True when this shell has no console, so the next child must be started hidden
	/// and handed to <see cref="Adopt"/>. <c>GetConsoleCP()</c> is 0 only without a console;
	/// <c>GetConsoleWindow()</c> is NOT a test -- it is also null for a windowless console.</summary>
	/// <summary>True when this process has a console (a terminal, or one it inherited): Ctrl+C can reach it.</summary>
	public static bool HasConsole => OperatingSystem.IsWindows() && GetConsoleCP() != 0;

	public static bool NeedsHiding
		{
		get
			{
			if (!OperatingSystem.IsWindows()) return false;
			if (GetConsoleCP() != 0) { CheckCodePage(); return false; }
			// no console: the session's keeper (Keeper), tried once; attached, the programs inherit its console
			lock (_lock)
				if (!_keeperTried) { _keeperTried = true; if (Keeper.TryAttach()) { CheckCodePage(); return false; } }
			return GetConsoleCP() == 0;
			}
		}
	private static bool _keeperTried;

	/// <summary>Before each program, on a hidden console (a keeper's, or one adopted from a first program): its code page
	/// set back to 65001 if a program changed it, with a warning (DRAFT wording). A console with a window is the user's:
	/// left as it is. ~10 us a check (measured 2026-12-19).</summary>
	private static void CheckCodePage()
		{
		_hidden ??= GetConsoleWindow() == IntPtr.Zero;
		if (_hidden != true) return;
		uint was = GetConsoleOutputCP();
		if (was == 65001) return;
		SetConsoleOutputCP(65001);
		SetConsoleCP(65001);
		Console.Error.WriteLine($"C#Bash: the console's code page was {was}, set back to 65001");
		}
	private static bool? _hidden;
	[DllImport("kernel32.dll")] private static extern uint GetConsoleOutputCP();

	/// <summary>True when this shell has no console, or a windowless one: a hidden console created
	/// for some C#Bash up the chain, whose host process sits in THAT shell's kill-on-close job. A
	/// child that outlives the shell must not depend on it: when the job closed, the host died and a
	/// detached child's console programs failed at once (`ping` returned instantly, measured
	/// 2026-10-05). Such a child gets a hidden console of its own instead. A real terminal (it has
	/// a window) is shared as before.</summary>
	public static bool ConsoleMayDieWithAShell =>
		OperatingSystem.IsWindows() && (GetConsoleCP() == 0 || GetConsoleWindow() == IntPtr.Zero);

	[DllImport("kernel32.dll")] private static extern IntPtr GetConsoleWindow();

	/// <summary>Attach this shell to the hidden console of a child started with CreateNoWindow.</summary>
	public static void Adopt(System.Diagnostics.Process child)
		{
		lock (_lock)
			{
			if (GetConsoleCP() != 0) return;   // a concurrent pipeline stage attached first
			try
				{
				var sw = System.Diagnostics.Stopwatch.StartNew();
				while (sw.ElapsedMilliseconds < AttachBudgetMs)
					{
					if (AttachConsole((uint)child.Id))
						{
						// the same byte-transparent code page Program.cs gives a real console
						SetConsoleCP(65001);
						SetConsoleOutputCP(65001);
						return;
						}
					if (child.HasExited) return;
					Thread.Yield();
					}
				}
			catch { }   // best effort: without the attach every child is still started hidden
			}
		}
	}
