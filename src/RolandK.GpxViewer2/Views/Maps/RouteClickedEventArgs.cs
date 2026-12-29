using RolandK.GpxViewer2.Model;

namespace RolandK.GpxViewer2.Views.Maps;

public class RouteClickedEventArgs(LoadedGpxFileTourInfo? clickedGpxTour) : EventArgs
{
    public LoadedGpxFileTourInfo? ClickedGpxTour { get; } = clickedGpxTour;
}
