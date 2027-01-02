using System.Collections.Concurrent;

namespace RolandK.GpxViewer2.Util;

public class ReusableMemoryStreams
{
    // Set default capacity to 50KB
    private const int DEFAULT_CAPACITY = 50 * 1024;

    // Streams above 1MB are not reused, otherwise their memory would be kept until the application closes
    private const int MAX_CAPACITY_TO_KEEP = 1024 * 1024;

    private readonly ConcurrentStack<MemoryStream> _memoryStreams = new();

    public int Count => _memoryStreams.Count;

    public static ReusableMemoryStreams Current { get; }

    static ReusableMemoryStreams()
    {
        Current = new ReusableMemoryStreams();
    }

    private ReusableMemoryStreams()
    {
    }

    public IDisposable UseMemoryStream(out MemoryStream memoryStream, int requiredCapacity = DEFAULT_CAPACITY)
    {
        memoryStream = this.TakeMemoryStream(requiredCapacity);

        var cachedMemoryStream = memoryStream;
        return new DummyDisposable(() => this.ReRegisterMemoryStream(cachedMemoryStream));
    }

    public MemoryStream TakeMemoryStream(int requiredCapacity = DEFAULT_CAPACITY)
    {
        if (!_memoryStreams.TryPop(out var result))
        {
            result = new MemoryStream(requiredCapacity);
        }
        else
        {
            if (result.Capacity < requiredCapacity) { result.Capacity = requiredCapacity; }
        }
        return result;
    }

    /// <summary>
    /// Makes the given stream available for reuse. Streams with a very large capacity are dropped.
    /// </summary>
    /// <exception cref="ArgumentException">The stream is closed or not writable.</exception>
    public void ReRegisterMemoryStream(MemoryStream memoryStream)
    {
        if (!memoryStream.CanWrite)
        {
            throw new ArgumentException(
                "Unable to reuse the stream, because it is closed or not writable.", nameof(memoryStream));
        }

        if (memoryStream.Capacity > MAX_CAPACITY_TO_KEEP) { return; }

        memoryStream.SetLength(0);
        _memoryStreams.Push(memoryStream);
    }

    public void Clear()
    {
        _memoryStreams.Clear();
    }
}
