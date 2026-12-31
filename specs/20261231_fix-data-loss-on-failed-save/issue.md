# Issue
A failed save destroys the original file. The .gpx file is overwritten directly, so an error during saving leaves a
truncated file behind (tested: a forced error took the file from 392 to 0 bytes).

Write to a temporary file first, then replace the original (see `GpxFileRepositoryNodeFile.SaveThisNodesContentsAsync`).
