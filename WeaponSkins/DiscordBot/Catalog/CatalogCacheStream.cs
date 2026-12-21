namespace WeaponSkinsBot.Catalog;

internal sealed class CatalogCacheStream : Stream
{
	private readonly Stream source;
	private readonly string destination;
	private readonly string temporary;
	private FileStream? output;

	public CatalogCacheStream(Stream source, string destination)
	{
		this.source = source;
		this.destination = destination;
		temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
			output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, true);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
	{
		var size = await source.ReadAsync(buffer, token);
		if (output != null && size > 0)
		{
			try { await output.WriteAsync(buffer[..size], token); }
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Discard(); }
		}
		return size;
	}

	public void Commit()
	{
		if (output == null) return;
		try
		{
			output.Dispose();
			output = null;
			File.Move(temporary, destination, overwrite: true);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Discard(); }
	}

	private void Discard()
	{
		try { output?.Dispose(); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
		output = null;
		try { File.Delete(temporary); }
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && output != null) Discard();
		base.Dispose(disposing);
	}

	public override bool CanRead => true;
	public override bool CanSeek => false;
	public override bool CanWrite => false;
	public override long Length => throw new NotSupportedException();
	public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
	public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	public override void Flush() { }
	public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
	public override void SetLength(long value) => throw new NotSupportedException();
	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
