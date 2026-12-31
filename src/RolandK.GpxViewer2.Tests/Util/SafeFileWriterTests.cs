using RolandK.GpxViewer2.Util;

namespace RolandK.GpxViewer2.Tests.Util;

public sealed class SafeFileWriterTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("SafeFileWriterTests").FullName;
    private readonly string _targetPath;

    public SafeFileWriterTests()
    {
        _targetPath = Path.Combine(_directory, "test.gpx");
        File.WriteAllText(_targetPath, "old");
    }

    public void Dispose()
    {
        Directory.Delete(_directory, true);
    }

    [Fact]
    public void Write_Success_LeavesOnlyTarget()
    {
        SafeFileWriter.Write(_targetPath, WriteNew);

        Assert.Equal("new", File.ReadAllText(_targetPath));
        Assert.Equal([_targetPath], Directory.GetFiles(_directory));
    }

    [Fact]
    public void Write_ReplaceCreatesBackup_BackupIsDeletedOnSuccess()
    {
        SafeFileWriter.Write(_targetPath, WriteNew, (temp, target, backup) =>
        {
            File.Move(target, backup);
            File.Move(temp, target);
        });

        Assert.Equal("new", File.ReadAllText(_targetPath));
        Assert.Equal([_targetPath], Directory.GetFiles(_directory));
    }

    [Fact]
    public void Write_ReplaceFailsWithUntouchedTarget_KeepsTarget()
    {
        var error = new IOException("Test");

        var thrown = Assert.Throws<IOException>(
            () => SafeFileWriter.Write(_targetPath, WriteNew, (_, _, _) => throw error));

        Assert.Same(error, thrown);
        Assert.Equal("old", File.ReadAllText(_targetPath));
        Assert.Equal([_targetPath], Directory.GetFiles(_directory));
    }

    [Fact]
    public void Write_ReplaceFailsAfterMovingTargetToBackup_RestoresTarget()
    {
        var error = new IOException("Test");

        var thrown = Assert.Throws<IOException>(
            () => SafeFileWriter.Write(_targetPath, WriteNew, (_, target, backup) =>
            {
                File.Move(target, backup);
                throw error;
            }));

        Assert.Same(error, thrown);
        Assert.Equal("old", File.ReadAllText(_targetPath));
        Assert.Equal([_targetPath], Directory.GetFiles(_directory));
    }

    [Fact]
    public void Write_ReplaceFailsAndTargetIsLost_KeepsTempFile()
    {
        var error = new IOException("Test");

        var thrown = Assert.Throws<IOException>(
            () => SafeFileWriter.Write(_targetPath, WriteNew, (_, target, _) =>
            {
                File.Delete(target);
                throw error;
            }));

        var remainingFile = Assert.Single(Directory.GetFiles(_directory));
        Assert.Equal("new", File.ReadAllText(remainingFile));
        Assert.Same(error, thrown.InnerException);
        Assert.Contains(Path.GetFileName(remainingFile), thrown.Message);
    }

    private static void WriteNew(string path) => File.WriteAllText(path, "new");
}
