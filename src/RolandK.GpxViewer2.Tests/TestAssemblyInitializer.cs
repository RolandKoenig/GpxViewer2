using System.Runtime.CompilerServices;

namespace RolandK.GpxViewer2.Tests;

/// <summary>
/// Global setup, executed once before any test of this assembly runs.
/// </summary>
internal static class TestAssemblyInitializer
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        AppBootstrapper.ConfigureGpxFileLoadingAndSaving();
    }
}
