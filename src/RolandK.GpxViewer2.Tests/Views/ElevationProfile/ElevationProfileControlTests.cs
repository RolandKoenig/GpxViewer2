using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using RolandK.Formats.Gpx;
using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Views.ElevationProfile;

namespace RolandK.GpxViewer2.Tests.Views.ElevationProfile;

public class ElevationProfileControlTests
{
    public ElevationProfileControlTests()
    {
        TestApp.Reset();
    }

    [AvaloniaTheory]
    [InlineData(600, 200)]
    [InlineData(60, 40)]
    [InlineData(5, 5)]
    public void Renders_without_exception(double width, double height)
    {
        ElevationProfileData?[] testData =
        [
            null,
            CreateProfileData(),
            CreateProfileData(null, null),
            CreateProfileData(100),
            CreateProfileData(-50, 100, 4000)
        ];
        foreach (var actData in testData)
        {
            // Arrange
            var (window, control) = ShowControl(actData, width, height);

            // Act (the pointer move triggers rendering with a hovered point)
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            window.MouseMove(new Point(width / 2, height / 2));
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();

            // Assert
            Assert.Equal(new Size(width, height), control.Bounds.Size);
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Hovered_point_follows_the_pointer()
    {
        // Arrange
        var (window, control) = ShowControl(CreateProfileData(100, 200, 300), 600, 200);
        Assert.Null(control.HoveredPoint);

        // Act / Assert
        window.MouseMove(new Point(580, 50));
        Assert.Equal(300, control.HoveredPoint?.ElevationM);

        window.MouseMove(new Point(320, 50));
        Assert.Equal(200, control.HoveredPoint?.ElevationM);

        // Labels of the Y-axis are outside of the plot area
        window.MouseMove(new Point(2, 50));
        Assert.Null(control.HoveredPoint);
    }

    [AvaloniaFact]
    public void Hovered_point_is_cleared_when_pointer_leaves_the_control()
    {
        // Arrange
        var (window, control) = ShowControl(CreateProfileData(100, 200, 300), 600, 200);
        window.MouseMove(new Point(320, 50));
        Assert.NotNull(control.HoveredPoint);

        // Act
        window.MouseMove(new Point(320, 350));

        // Assert
        Assert.Null(control.HoveredPoint);
    }

    [AvaloniaFact]
    public void Hovered_point_is_cleared_when_data_changes()
    {
        // Arrange
        var (window, control) = ShowControl(CreateProfileData(100, 200, 300), 600, 200);
        window.MouseMove(new Point(320, 50));
        Assert.NotNull(control.HoveredPoint);

        // Act
        control.ProfileData = CreateProfileData(500, 600);

        // Assert
        Assert.Null(control.HoveredPoint);
    }

    private static (Window Window, ElevationProfileControl Control) ShowControl(
        ElevationProfileData? data, double width, double height)
    {
        var control = new ElevationProfileControl
        {
            ProfileData = data,
            Width = width,
            Height = height
        };

        // Use a canvas to get some free space around the control
        var canvas = new Canvas();
        canvas.Children.Add(control);

        var window = new Window { Width = 800, Height = 400, Content = canvas };
        window.Show();
        return (window, control);
    }

    private static ElevationProfileData CreateProfileData(params double?[] elevations)
    {
        var segment = new GpxTrackSegment();
        for (var loop = 0; loop < elevations.Length; loop++)
        {
            segment.Points.Add(new GpxWaypoint
            {
                Latitude = 49.0 + loop * 0.01,
                Longitude = 10.0,
                Elevation = elevations[loop]
            });
        }

        var track = new GpxTrack();
        track.Segments.Add(segment);
        var gpxFile = new GpxFile();
        gpxFile.Tracks.Add(track);
        return ElevationProfileData.FromTour(new LoadedGpxFile("test.gpx", gpxFile).Tours[0]);
    }
}
