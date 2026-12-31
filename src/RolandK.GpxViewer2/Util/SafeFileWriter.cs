namespace RolandK.GpxViewer2.Util;

public static class SafeFileWriter
{
    /// <summary>
    /// Writes a file without risking its previous contents. The given action writes to a temporary file in the
    /// same directory, which replaces the target only after everything was written successfully.
    /// </summary>
    /// <param name="targetPath">The file to be created or replaced.</param>
    /// <param name="writeToPath">Writes the new contents to the path it receives.</param>
    public static void Write(string targetPath, Action<string> writeToPath)
        => Write(targetPath, writeToPath, ReplaceFile);

    /// <inheritdoc cref="Write(string,Action{string})"/>
    /// <param name="replaceFile">Receives temp, target and backup path. Exchangeable to test failures.</param>
    public static void Write(
        string targetPath, Action<string> writeToPath, Action<string, string, string> replaceFile)
    {
        // Replace the file behind a symbolic link, not the link itself
        var targetInfo = new FileInfo(targetPath);
        targetPath = targetInfo.LinkTarget != null
            ? targetInfo.ResolveLinkTarget(returnFinalTarget: true)!.FullName
            : targetInfo.FullName;

        var targetExists = File.Exists(targetPath);
        if (targetExists)
        {
            // Replacing only needs access to the directory on Unix. Ensure that write protected files stay protected.
            using var _ = new FileStream(targetPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
        }

        // Same directory, because replacing is only atomic within the same volume
        var tempPathWithoutExtension = Path.Combine(Path.GetDirectoryName(targetPath)!, $".{Guid.NewGuid():N}");
        var tempPath = tempPathWithoutExtension + ".tmp";
        var backupPath = tempPathWithoutExtension + ".bak";
        try
        {
            writeToPath(tempPath);

            // Ensure that the contents are on disk before the original gets replaced
            using var tempStream = new FileStream(tempPath, FileMode.Open, FileAccess.ReadWrite);
            tempStream.Flush(flushToDisk: true);
        }
        catch
        {
            // The target was not touched yet and the temporary file may be incomplete
            TryDelete(tempPath);
            throw;
        }

        try
        {
            if (targetExists)
            {
                replaceFile(tempPath, targetPath, backupPath);
            }
            else
            {
                File.Move(tempPath, targetPath);
            }
        }
        catch (Exception e)
        {
            // A failed replace may have moved the original to the backup path already
            if (!File.Exists(targetPath) && File.Exists(backupPath))
            {
                TryMove(backupPath, targetPath);
            }

            if (!File.Exists(targetPath))
            {
                // The remaining files may be the only copies, so keep them and tell where they are
                var remainingFiles = new[] { tempPath, backupPath }.Where(File.Exists);
                throw new IOException(
                    $"Unable to write '{targetPath}'. Contents are kept in: {string.Join(", ", remainingFiles)}", e);
            }

            TryDelete(tempPath);
            throw;
        }

        TryDelete(backupPath);
    }

    private static void ReplaceFile(string tempPath, string targetPath, string backupPath)
    {
        if (OperatingSystem.IsWindows())
        {
            // Keeps attributes, permissions and the casing of the original file name. Without a backup, a failure
            // could remove the original. Not all file systems support merging metadata, this must not block saving.
            File.Replace(tempPath, targetPath, backupPath, ignoreMetadataErrors: true);
            return;
        }

        try
        {
            File.SetUnixFileMode(tempPath, File.GetUnixFileMode(targetPath));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Not all file systems support file modes, this must not block saving
        }

        // No backup needed, this is a single atomic rename on Unix
        File.Move(tempPath, targetPath, overwrite: true);
    }

    private static void TryMove(string sourcePath, string targetPath)
    {
        try
        {
            File.Move(sourcePath, targetPath);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The caller checks whether the target exists
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Don't hide the original exception
        }
    }
}
