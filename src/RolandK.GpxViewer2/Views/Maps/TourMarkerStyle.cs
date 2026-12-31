using Mapsui.Styles;

namespace RolandK.GpxViewer2.Views.Maps;

public enum TourMarkerType
{
    Start,

    Destination
}

/// <summary>
/// Renders a flag for the start or the destination of a tour, see <see cref="TourMarkerStyleRenderer"/>.
/// </summary>
public class TourMarkerStyle(TourMarkerType markerType) : BaseStyle
{
    public TourMarkerType MarkerType { get; } = markerType;
}
