namespace Bash.Evaluator;

/// <summary>
/// A redirect's own file (`&gt; f`, `3&gt; f`): an ordinary write stream until a background job is started while it is in
/// force. The job then has a handle of its own on the file (<see cref="JobOutput"/>), and from there on this one too writes at
/// the file's end, whoever wrote last, as bash's fork shares one offset between them; at its own offset it would write over
/// what the job wrote.
/// </summary>
public sealed class RedirectFile(string path) : FileStream(path, FileMode.Create, FileAccess.Write, ShellFile.Share)
	{
	private FileStream? _shared;

	public void ShareWithJob()
		{
		if (_shared is not null) return;
		base.Flush();
		_shared = ShellFile.Append(Name);
		}

	public override void Write(byte[] buffer, int offset, int count)
		{
		if (_shared is null) base.Write(buffer, offset, count);
		else _shared.Write(buffer, offset, count);
		}
	public override void Write(ReadOnlySpan<byte> buffer) { var b = buffer.ToArray(); Write(b, 0, b.Length); }
	public override void WriteByte(byte value) => Write([value], 0, 1);   // FileStream's own goes past Write
	protected override void Dispose(bool disposing)
		{
		if (disposing) _shared?.Dispose();
		base.Dispose(disposing);
		}
	}

/// <summary>
/// A background job's own handles on the files its starting shell's output goes to. bash forks, so a job keeps its copy of
/// each descriptor for as long as it runs; here it used the shell's own writer, which the redirect's end closed under it:
/// `for i in 1 2; do (sleep 1; echo $i) &amp; done &gt; f; wait` left f empty, and several jobs at once spoiled each other's
/// lines (bugs list 56, 2026-12-25). Pipes and `$( )` are not covered: to wait for a job there is another question.
/// </summary>
internal sealed class JobOutput : IDisposable
	{
	private readonly Dictionary<Stream, FileStream> _own = new(ReferenceEqualityComparer.Instance);
	private readonly Dictionary<TextWriter, TextWriter> _writers = new(ReferenceEqualityComparer.Instance);

	/// <summary>What the job writes to, made by the starting shell before the job's thread starts: <paramref name="state"/>
	/// and the job's descriptors <paramref name="fds"/>, each file with a handle of the job's own.</summary>
	public ConsoleMux.State Own(ConsoleMux.State state, Dictionary<int, Stream> fds)
		{
		foreach (var (fd, stream) in fds.ToList())
			if (Own(stream) is { } own) fds[fd] = own;
		return state with { Out = Own(state.Out), Err = Own(state.Err), Raw = state.Raw is { } raw ? Own(raw) ?? raw : null };
		}

	private TextWriter? Own(TextWriter? w)
		{
		if (w is not StreamWriter sw) return w;
		if (_writers.TryGetValue(sw, out var have)) return have;   // `2>&1`: one writer, so the order holds
		sw.Flush();
		if (Own(sw.BaseStream) is not { } own) return w;
		return _writers[sw] = new StreamWriter(own, ShellEncoding.Utf8) { AutoFlush = sw.AutoFlush, NewLine = "\n" };
		}

	private FileStream? Own(Stream s)
		{
		if (_own.TryGetValue(s, out var have)) return have;
		if (s is not FileStream { CanWrite: true, CanRead: false } fs) return null;
		if (fs is not RedirectFile && !ShellFile.IsAppend(fs)) return null;   // `<>`, a device
		try
			{
			(fs as RedirectFile)?.ShareWithJob();
			return _own[s] = ShellFile.Append(ShellFile.PathOf(fs));
			}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ObjectDisposedException) { return null; }
		}

	/// <summary>The job has ended: what its builtins left buffered is written, and its handles go.</summary>
	public void Dispose()
		{
		foreach (var w in _writers.Values) try { w.Flush(); } catch (Exception) { }
		foreach (var f in _own.Values) try { f.Dispose(); } catch (Exception) { }
		}
	}
