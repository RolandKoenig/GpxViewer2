using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Model.GpxXmlExtensions;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using NetTopologySuite.Geometries;
using RolandK.Formats.Gpx;

namespace RolandK.GpxViewer2.Views.Maps;

#pragma warning disable CS8670 // Object or collection initializer implicitly dereferences possibly null member.

public static class GpxRenderingHelper
{
    /// <summary>
    /// Direction arrows and start / destination markers are hidden when zoomed out further than this resolution (world units per pixel).
    /// </summary>
    private const double SELECTION_DETAILS_MAX_RESOLUTION = 80;
    
    private static readonly Dictionary<GpxTourLineStringType, IStyle> _lineStringStyles = new()
    {
        {
            GpxTourLineStringType.Default, new VectorStyle
            {
                Fill = null,
                Outline = null,
                Line =
                {
                    Color = Color.Gray,
                    Width = 4
                }
            }
        },
        {
            GpxTourLineStringType.Planned, new VectorStyle
            {
                Fill = null,
                Outline = null,
                Line =
                {
                    Color = Color.Yellow,
                    Width = 4
                }
            }
        },
        {
            GpxTourLineStringType.Succeeded, new VectorStyle
            {
                Fill = null,
                Outline = null,
                Line =
                {
                    Color = Color.Green,
                    Width = 4
                }
            }
        },
        {
            GpxTourLineStringType.Selected, new VectorStyle
            {
                Fill = null,
                Outline = null,
                Line =
                {
                    Color = Color.Blue,
                    Width = 6
                }
            }
        }
    };

    private static readonly IStyle _directionArrowStyle = new DirectionArrowStyle
    {
        MaxVisible = SELECTION_DETAILS_MAX_RESOLUTION
    };

    private static readonly IStyle _startMarkerStyle = new TourMarkerStyle(TourMarkerType.Start)
    {
        MaxVisible = SELECTION_DETAILS_MAX_RESOLUTION
    };

    private static readonly IStyle _destinationMarkerStyle = new TourMarkerStyle(TourMarkerType.Destination)
    {
        MaxVisible = SELECTION_DETAILS_MAX_RESOLUTION
    };

    public static LineString? GpxWaypointsToMapsuiGeometry(
        this IReadOnlyList<GpxWaypoint> waypoints,
        int skipPointsCount)
    {
        var linePoints = new List<Coordinate>();
        // var pointCount = 0;
        for (var loop = 0; loop < waypoints.Count; loop++)
        {
            if ((loop < waypoints.Count - 1) &&
                (skipPointsCount != 0) &&
                (loop % skipPointsCount > 0))
            {
                continue;
            }

            var actPoint = waypoints[loop];

            var point = SphericalMercator.FromLonLat(actPoint.Longitude, actPoint.Latitude);
            linePoints.Add(new Coordinate(point.x, point.y));
        }

        if (linePoints.Count < 2)
        {
            return null;
        }

        return new LineString(linePoints.ToArray());
    }

    public static IStyle CreateLineStringStyle(GpxTourLineStringType lineStringType)
    {
        return _lineStringStyles[lineStringType];
    }

    public static IStyle CreateDirectionArrowStyle()
    {
        return _directionArrowStyle;
    }

    /// <summary>
    /// Creates markers for the start and the destination of the whole tour (not for each segment).
    /// </summary>
    public static IReadOnlyList<PointFeature> CreateMarkerFeaturesForTour(LoadedGpxFileTourInfo tour)
    {
        // Segments with less than two points are not visible on the map
        var visibleSegments = tour.Segments
            .Where(x => x.Points.Count >= 2)
            .ToArray();
        if (visibleSegments.Length == 0)
        {
            return [];
        }

        return
        [
            CreateMarkerFeature(visibleSegments[^1].Points[^1], _destinationMarkerStyle),
            CreateMarkerFeature(visibleSegments[0].Points[0], _startMarkerStyle)
        ];
    }

    private static PointFeature CreateMarkerFeature(GpxWaypoint waypoint, IStyle style)
    {
        var (x, y) = SphericalMercator.FromLonLat(waypoint.Longitude, waypoint.Latitude);
        return new PointFeature(x, y)
        {
            Styles = [style]
        };
    }

    public static IStyle CreateLineStringStyleForTour(LoadedGpxFileTourInfo tour)
    {
        var lineStringType = tour.RawTourExtensionData.State switch
        {
            GpxTrackState.Planned => GpxTourLineStringType.Planned,
            GpxTrackState.Succeeded => GpxTourLineStringType.Succeeded,
            _ => GpxTourLineStringType.Default
        };

        return _lineStringStyles[lineStringType];
    }
}
