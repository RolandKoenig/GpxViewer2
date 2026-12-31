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
        var tempPath = Path.Combine(Path.GetDirectoryName(targetPath)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            writeToPath(tempPath);

            // Ensure that the contents are on disk before the original gets replaced
            using (var tempStream = new FileStream(tempPath, FileMode.Open, FileAccess.ReadWrite))
            {
                tempStream.Flush(flushToDisk: true);
            }

            if (!targetExists)
            {
                File.Move(tempPath, targetPath);
                return;
            }

            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(tempPath, File.GetUnixFileMode(targetPath));
            }
            // On Windows, File.Replace keeps attributes, permissions and the casing of the original file name
            File.Replace(tempPath, targetPath, destinationBackupFileName: null);
        }
        catch
        {
            TryDelete(tempPath);
            throw;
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
