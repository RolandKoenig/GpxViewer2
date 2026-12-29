using RolandK.GpxViewer2.Model;
using RolandK.AvaloniaExtensions.ViewServices.Base;

namespace RolandK.GpxViewer2.Views.Maps;

public interface IMapsViewService : IViewService
{
    event EventHandler<RouteClickedEventArgs> RouteClicked;

    event EventHandler<RouteClickedEventArgs> RouteDoubleClicked;

    void AddAvailableGpxTours(IEnumerable<LoadedGpxFileTourInfo> newGpxTours);

    IReadOnlyList<LoadedGpxFileTourInfo> GetAvailableGpxTours();

    void RemoveAvailableGpxTours(IEnumerable<LoadedGpxFileTourInfo> existingGpxTours);

    void UpdateGpxTourVisualization();

    void SetSelectedGpxTours(IReadOnlyList<LoadedGpxFileTourInfo> selection);

    IReadOnlyList<LoadedGpxFileTourInfo> GetSelectedGpxTours();

    void ZoomToDefaultLocation();

    void ZoomToTours(IReadOnlyList<LoadedGpxFileTourInfo> tours);
}
