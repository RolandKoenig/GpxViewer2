using Mapsui.Projections;
using RolandK.Formats.Gpx;
using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Views.Maps;

namespace RolandK.GpxViewer2.Tests.Views.Maps;

public class GpxRenderingHelperTests
{
    [Fact]
    public void CreateMarkerFeaturesForTour_ShouldUseFirstAndLastPointOfTour_WhenTourHasMultipleSegments()
    {
        // Arrange
        var tour = CreateTour([(10, 49), (11, 49)], [(12, 49), (13, 50)]);

        // Act
        var features = GpxRenderingHelper.CreateMarkerFeaturesForTour(tour);

        // Assert
        Assert.Equal(2, features.Count);
        AssertMarker(features, TourMarkerType.Start, 10, 49);
        AssertMarker(features, TourMarkerType.Destination, 13, 50);
    }

    [Fact]
    public void CreateMarkerFeaturesForTour_ShouldIgnoreSegmentsWithoutVisibleLine()
    {
        // Arrange
        var tour = CreateTour([(1, 1)], [(10, 49), (11, 49)], []);

        // Act
        var features = GpxRenderingHelper.CreateMarkerFeaturesForTour(tour);

        // Assert
        AssertMarker(features, TourMarkerType.Start, 10, 49);
        AssertMarker(features, TourMarkerType.Destination, 11, 49);
    }

    [Fact]
    public void CreateMarkerFeaturesForTour_ShouldReturnNothing_WhenTourHasNoPoints()
    {
        Assert.Empty(GpxRenderingHelper.CreateMarkerFeaturesForTour(CreateTour([])));
    }

    private static void AssertMarker(
        IEnumerable<Mapsui.Layers.PointFeature> features, TourMarkerType markerType,
        double longitude, double latitude)
    {
        var feature = Assert.Single(
            features,
            x => x.Styles.OfType<TourMarkerStyle>().Single().MarkerType == markerType);
        var (x, y) = SphericalMercator.FromLonLat(longitude, latitude);
        Assert.Equal(x, feature.Point.X, 6);
        Assert.Equal(y, feature.Point.Y, 6);
    }

    private static LoadedGpxFileTourInfo CreateTour(params (double Longitude, double Latitude)[][] segments)
    {
        var track = new GpxTrack();
        foreach (var actSegmentPoints in segments)
        {
            var segment = new GpxTrackSegment();
            segment.Points.AddRange(actSegmentPoints.Select(
                x => new GpxWaypoint { Longitude = x.Longitude, Latitude = x.Latitude }));
            track.Segments.Add(segment);
        }

        var gpxFile = new GpxFile();
        gpxFile.Tracks.Add(track);
        return new LoadedGpxFile("Test", gpxFile).Tours[0];
    }
}
