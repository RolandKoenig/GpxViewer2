using RolandK.Formats.Gpx;
using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Util;
using RolandK.GpxViewer2.Views.ElevationProfile;

namespace RolandK.GpxViewer2.Tests.Views.ElevationProfile;

public class ElevationProfileDataTests
{
    // Distance between two points with a difference of 0.01 degrees in latitude
    private static readonly double STEP_KM = GeoCalculator.CalculateDistanceMeters(
        new GpxWaypoint { Latitude = 0.0, Longitude = 10.0 },
        new GpxWaypoint { Latitude = 0.01, Longitude = 10.0 }) / 1000.0;

    [Fact]
    public void FromTour_ShouldAccumulateDistance()
    {
        // Act
        var data = ElevationProfileData.FromTour(CreateTour([(0, 100), (1, 300), (3, 200)]));

        // Assert
        AssertPoints(Assert.Single(data.Segments), (0, 100), (1, 300), (3, 200));
        Assert.Equal(3 * STEP_KM, data.TotalDistanceKm, 6);
        Assert.Equal(300, data.MaxElevationM);
    }

    [Fact]
    public void FromTour_ShouldNotCountGapsBetweenSegments()
    {
        // Arrange
        var tour = CreateTour([(0, 100), (1, 200)], [(50, 300), (52, 400)]);

        // Act
        var data = ElevationProfileData.FromTour(tour);

        // Assert
        Assert.Equal(2, data.Segments.Count);
        AssertPoints(data.Segments[0], (0, 100), (1, 200));
        AssertPoints(data.Segments[1], (1, 300), (3, 400));
        Assert.Equal(tour.DistanceKm, data.TotalDistanceKm, 9);
    }

    [Fact]
    public void FromTour_ShouldSkipPointsWithoutElevation_ButCountTheirDistance()
    {
        // Act
        var data = ElevationProfileData.FromTour(
            CreateTour([(0, null), (1, 100), (2, null), (3, 200), (4, null)]));

        // Assert
        AssertPoints(Assert.Single(data.Segments), (1, 100), (3, 200));
        Assert.Equal(4 * STEP_KM, data.TotalDistanceKm, 6);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void FromTour_ShouldSkipPointsWithNonFiniteElevation_ButCountTheirDistance(double elevation)
    {
        // Act
        var data = ElevationProfileData.FromTour(
            CreateTour([(0, 100), (1, elevation), (2, 200), (3, elevation)]));

        // Assert
        AssertPoints(Assert.Single(data.Segments), (0, 100), (2, 200));
        Assert.Equal(3 * STEP_KM, data.TotalDistanceKm, 6);
        Assert.Equal(200, data.MaxElevationM);
    }

    [Fact]
    public void FromTour_ShouldHaveNoPoints_WhenThereIsNoElevation()
    {
        // Act
        var data = ElevationProfileData.FromTour(CreateTour([(0, null), (1, null)]));

        // Assert
        Assert.Empty(data.Segments);
        Assert.Equal(STEP_KM, data.TotalDistanceKm, 6);
        Assert.Equal(0, data.MaxElevationM);
        Assert.Null(data.FindNearestPoint(0));
    }

    [Fact]
    public void FromTour_ShouldIgnoreEmptySegments()
    {
        // Act
        var data = ElevationProfileData.FromTour(CreateTour([], [(0, 100), (1, 200)], []));

        // Assert
        AssertPoints(Assert.Single(data.Segments), (0, 100), (1, 200));
    }

    [Theory]
    [InlineData(-5, 100)]   // Before the first
    [InlineData(0, 100)]
    [InlineData(0.4, 100)]
    [InlineData(0.6, 200)]
    [InlineData(1, 200)]
    [InlineData(1.9, 200)]
    [InlineData(2.1, 300)]
    [InlineData(10, 300)]   // After the last
    public void FindNearestPoint_ShouldReturnNearestPoint(double steps, double expectedElevation)
    {
        // Arrange
        var data = ElevationProfileData.FromTour(CreateTour([(0, 100), (1, 200), (3, 300)]));

        // Act
        var point = data.FindNearestPoint(steps * STEP_KM);

        // Assert
        Assert.Equal(expectedElevation, point?.ElevationM);
    }

    private static void AssertPoints(
        IReadOnlyList<ElevationProfilePoint> actual, params (double Steps, double Elevation)[] expected)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var loop = 0; loop < expected.Length; loop++)
        {
            Assert.Equal(expected[loop].Steps * STEP_KM, actual[loop].DistanceKm, 6);
            Assert.Equal(expected[loop].Elevation, actual[loop].ElevationM, 6);
        }
    }

    private static LoadedGpxFileTourInfo CreateTour(params (int Steps, double? Elevation)[][] segments)
    {
        var track = new GpxTrack();
        foreach (var actSegmentPoints in segments)
        {
            var segment = new GpxTrackSegment();
            foreach (var (steps, elevation) in actSegmentPoints)
            {
                segment.Points.Add(new GpxWaypoint
                {
                    Latitude = steps * 0.01,
                    Longitude = 10.0,
                    Elevation = elevation
                });
            }
            track.Segments.Add(segment);
        }

        var gpxFile = new GpxFile();
        gpxFile.Tracks.Add(track);
        return new LoadedGpxFile("test.gpx", gpxFile).Tours[0];
    }
}
