using Avalonia;
using RolandK.AvaloniaExtensions.ExceptionHandling;

namespace RolandK.GpxViewer2.Desktop;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            AppBootstrapper.ConfigureGpxFileLoadingAndSaving();
            
            BuildAvaloniaApp(args)
                .StartWithClassicDesktopLifetime(args);
            return 0;
        }
        catch (Exception ex)
        {
            GlobalErrorReporting.TryShowBlockingGlobalExceptionDialogInAnotherProcess(
                ex,
                ".RKGpxViewer2",
                "RolandK.GpxViewer2.Desktop.ExceptionViewer");
            throw;
        }
    }
    
    // Parameterless overload, don't remove; used by visual designer.
    // ReSharper disable once UnusedMember.Global
    public static AppBuilder BuildAvaloniaApp()
        => BuildAvaloniaApp([]);

    private static AppBuilder BuildAvaloniaApp(string[] args)
        => AppBootstrapper.BuildAvaloniaApp(args)
#if DEBUG
            .WithDeveloperTools();
#else
            ;
#endif 
}