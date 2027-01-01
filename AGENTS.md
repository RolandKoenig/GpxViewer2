# AGENTS.md
Guidance for AI coding agents working in this repository.



# Common Part
## Spec Driven Development
 - Specs are placed in /specs/{feature-name}/issue.md where feature-name is also a part of the branch name (feature/{feature-name})
   - feature-names start with the date, when the issue was created (format yyyymmdd)
   - Full format: {yyyymmdd}_short-name-of-the-feature
 - Specs are written in Markdown format
 - Steps from plan phase (if any) are written to /specs/{feature-name}/plan.md

## Common Directories
 - `/.github/workflows` – CI/CD pipeline (build, test)
 - `/src` – all source code and test projects
 - `/specs` – feature specs (see "Spec Driven Development")
 - `/scripts` – PowerShell scripts for build/test/publish

## Common files
 - `Directory.Build.props` – shared C# settings for all projects (net11.0, nullable, TreatWarningsAsErrors)
 - `global.json` – pinned .NET SDK version; tests run on Microsoft.Testing.Platform



# Project Specific Part
## Structure
GPXviewer 2 is a cross-platform application to view .gpx (GPS Exchange Format) files. It is built on .NET, Avalonia and Mapsui

## Build & Test
 - `dotnet build RolandK.GpxViewer2.core.slnf`
 - `dotnet test RolandK.GpxViewer2.core.slnf`

## Licensed Avalonia tooling
The Avalonia License is placed in AvaloniaLicense.local.props. This one is not pushed to the repository - every developer should have their own. Load features which require the license only if the license file is available.

## Rules
 - Never read or print AvaloniaLicense.local.props. Only check whether it exists.