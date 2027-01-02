using RolandK.GpxViewer2.Util;

namespace RolandK.GpxViewer2.Tests.Util;

/// <summary>
/// The pool is shared within the process, so other tests (e.g. saving files) must not run in parallel.
/// </summary>
[CollectionDefinition(nameof(ReusableMemoryStreamsTests), DisableParallelization = true)]
public sealed class ReusableMemoryStreamsTestCollection;

[Collection(nameof(ReusableMemoryStreamsTests))]
public sealed class ReusableMemoryStreamsTests : IDisposable
{
    private readonly ReusableMemoryStreams _pool = ReusableMemoryStreams.Current;

    public ReusableMemoryStreamsTests()
    {
        _pool.Clear();
    }

    public void Dispose()
    {
        _pool.Clear();
    }

    [Fact]
    public void UseMemoryStream_SecondUse_GetsSameStreamEmpty()
    {
        MemoryStream first;
        using (_pool.UseMemoryStream(out first))
        {
            first.Write([1, 2, 3]);
        }

        using (_pool.UseMemoryStream(out var second))
        {
            Assert.Same(first, second);
            Assert.Equal(0, second.Length);
            Assert.Equal(0, second.Position);
        }
    }

    [Fact]
    public void UseMemoryStream_NestedUse_GetsDifferentStreams()
    {
        using (_pool.UseMemoryStream(out var first))
        using (_pool.UseMemoryStream(out var second))
        {
            Assert.NotSame(first, second);
        }

        Assert.Equal(2, _pool.Count);
    }

    [Fact]
    public void TakeMemoryStream_ReusedStreamIsTooSmall_IncreasesCapacity()
    {
        var stream = new MemoryStream(10);
        _pool.ReRegisterMemoryStream(stream);

        var result = _pool.TakeMemoryStream(100);

        Assert.Same(stream, result);
        Assert.True(result.Capacity >= 100);
    }

    [Theory]
    [InlineData(1024 * 1024, 1)]
    [InlineData(1024 * 1024 + 1, 0)]
    public void ReRegisterMemoryStream_KeepsStreamsUpToMaximumCapacity(int capacity, int expectedCount)
    {
        _pool.ReRegisterMemoryStream(new MemoryStream(capacity));

        Assert.Equal(expectedCount, _pool.Count);
    }

    [Fact]
    public void ReRegisterMemoryStream_ClosedStream_Throws()
    {
        var stream = new MemoryStream();
        stream.Dispose();

        Assert.Throws<ArgumentException>(() => _pool.ReRegisterMemoryStream(stream));
        Assert.Equal(0, _pool.Count);
    }
}
