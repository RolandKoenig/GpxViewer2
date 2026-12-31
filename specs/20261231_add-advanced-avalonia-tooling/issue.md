# Issue
Advanced Avalonia tooling (Diagnostics Support, HotReload) should be available if a license is available.
The license is placed in AvaloniaLicense.local.props. This one is not pushed to the repository - every developer should
have their own. Load features which require the license only if the license file is available.