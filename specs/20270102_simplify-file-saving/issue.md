# Issue
Saving over a temporary file (see [20261231_fix-data-loss-on-failed-save](../20261231_fix-data-loss-on-failed-save/issue.md))
is too complicated. Replacing the original file needs special handling per operating system, for symbolic links,
file modes, write protection and backups.

Serialize to a `MemoryStream` first, then write the result directly into the original file. Remove `SafeFileWriter`.

An error during serialization must still keep the original file untouched.

## Accepted risk
The original file can be damaged if writing itself is interrupted (disk full, drive disconnected, crash, power loss).
As long as the app keeps running, the changes stay in memory and the user can save again.

The higher memory usage is acceptable, because .gpx files are normally small.
