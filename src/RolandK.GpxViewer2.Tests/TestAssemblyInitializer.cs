using System.Runtime.CompilerServices;
using RolandK.Formats.Gpx;
using RolandK.GpxViewer2.Model.GpxXmlExtensions;

namespace RolandK.GpxViewer2.Tests;

/// <summary>
/// Global setup, executed once before any test of this assembly runs.
/// </summary>
internal static class TestAssemblyInitializer
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // Same registrations as in Program.cs
        GpxFile.RegisterExtensionType(typeof(TrackExtension));
        GpxFile.RegisterExtensionType(typeof(RouteExtension));
        GpxFile.RegisterNamespace("rkgpxv", "http://gpxviewer.rolandk.net/");
    }
}
