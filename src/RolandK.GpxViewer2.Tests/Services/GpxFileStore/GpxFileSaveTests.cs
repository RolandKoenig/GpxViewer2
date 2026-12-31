using RolandK.GpxViewer2.Services.GpxFileStore;
using RolandK.GpxViewer2.ValueObjects;

namespace RolandK.GpxViewer2.Tests.Services.GpxFileStore;

public sealed class GpxFileSaveTests : IDisposable
{
    private const string GPX_CONTENT =
        """
        <?xml version="1.0" encoding="utf-8"?>
        <gpx version="1.1" creator="Test" xmlns="http://www.topografix.com/GPX/1/1">
          <trk>
            <name>Original</name>
            <trkseg>
              <trkpt lat="49.1" lon="11.1" />
              <trkpt lat="49.2" lon="11.2" />
            </trkseg>
          </trk>
        </gpx>
        """;

    private readonly string _directory = Directory.CreateTempSubdirectory("GpxFileSaveTests").FullName;
    private readonly string _filePath;

    public GpxFileSaveTests()
    {
        _filePath = Path.Combine(_directory, "test.gpx");
        File.WriteAllText(_filePath, GPX_CONTENT);
    }

    public void Dispose()
    {
        Directory.Delete(_directory, true);
    }

    [Fact]
    public async Task Save_ReplacesOriginalFile()
    {
        var node = LoadAndRename(_filePath, "Changed");

        await SaveAsync(node);

        Assert.False(node.ContentsChanged);
        Assert.Contains("Changed", File.ReadAllText(_filePath));
        Assert.Equal([_filePath], Directory.GetFiles(_directory));
    }

    [Fact]
    public async Task Save_WhenSerializationFails_KeepsOriginalFile()
    {
        // This character is not allowed in xml
        var node = LoadAndRename(_filePath, "Invalid \u0001");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => SaveAsync(node));
        Assert.IsType<ArgumentException>(exception.InnerException);

        Assert.True(node.ContentsChanged);
        Assert.Equal(GPX_CONTENT, File.ReadAllText(_filePath));
        Assert.Equal([_filePath], Directory.GetFiles(_directory));
    }

    [Fact]
    public async Task Save_WhenOriginalFileWasDeleted_CreatesFile()
    {
        var node = LoadAndRename(_filePath, "Changed");
        File.Delete(_filePath);

        await SaveAsync(node);

        Assert.Contains("Changed", File.ReadAllText(_filePath));
    }

    [Fact]
    public async Task Save_OnUnix_KeepsSymbolicLinkAndFileMode()
    {
        if (OperatingSystem.IsWindows()) { return; }

        const UnixFileMode FILE_MODE = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupWrite;
        File.SetUnixFileMode(_filePath, FILE_MODE);
        var linkPath = Path.Combine(_directory, "link.gpx");
        File.CreateSymbolicLink(linkPath, _filePath);

        await SaveAsync(LoadAndRename(linkPath, "Changed"));

        Assert.Equal(_filePath, new FileInfo(linkPath).LinkTarget);
        Assert.Contains("Changed", File.ReadAllText(_filePath));
        Assert.Equal(FILE_MODE, File.GetUnixFileMode(_filePath));
    }

    [Fact]
    public async Task Save_WhenFileIsReadOnly_FailsAndKeepsOriginalFile()
    {
        var node = LoadAndRename(_filePath, "Changed");
        File.SetAttributes(_filePath, FileAttributes.ReadOnly);
        try
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => SaveAsync(node));
            Assert.Equal(GPX_CONTENT, File.ReadAllText(_filePath));
        }
        finally
        {
            File.SetAttributes(_filePath, FileAttributes.Normal);
        }
    }

    private static GpxFileRepositoryNode LoadAndRename(string filePath, string newTrackName)
    {
        var node = new GpxFileRepositoryService().LoadFileNode(new FileOrDirectoryPath(filePath));
        var gpxFile = node.GetAssociatedGpxFile()!;
        gpxFile.RawGpxFile.Tracks[0].Name = newTrackName;
        gpxFile.ContentsChanged = true;
        return node;
    }

    private static async Task SaveAsync(GpxFileRepositoryNode node)
    {
        await foreach (var _ in node.SaveAsync()) { }
    }
}
