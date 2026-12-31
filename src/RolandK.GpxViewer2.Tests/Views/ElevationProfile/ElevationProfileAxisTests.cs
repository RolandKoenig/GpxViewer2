using RolandK.GpxViewer2.Views.ElevationProfile;

namespace RolandK.GpxViewer2.Tests.Views.ElevationProfile;

public class ElevationProfileAxisTests
{
    [Theory]
    [InlineData(-10, 1000)]
    [InlineData(0, 1000)]
    [InlineData(800, 1000)]
    [InlineData(1000, 1000)]
    [InlineData(1000.1, 1500)]
    [InlineData(3120, 3500)]
    [InlineData(3500, 3500)]
    [InlineData(8848, 9000)]
    public void CreateForElevation_ShouldCalculateMaximum(double maxElevation, double expectedMaximum)
    {
        Assert.Equal(expectedMaximum, ElevationProfileAxis.CreateForElevation(maxElevation, 200, 30).Maximum);
    }

    [Theory]
    [InlineData(20, new double[] { 0 })]
    [InlineData(100, new double[] { 0, 1000, 2000, 3000 })]
    [InlineData(200, new double[] { 0, 500, 1000, 1500, 2000, 2500, 3000 })]
    public void CreateForElevation_ShouldAdaptTicksToAvailableSpace(double pixels, double[] expectedTicks)
    {
        Assert.Equal(expectedTicks, ElevationProfileAxis.CreateForElevation(3000, pixels, 30).Ticks);
    }

    [Fact]
    public void CreateForDistance_ShouldUseExactMaximum_AndRoundTicks()
    {
        // Act
        var axis = ElevationProfileAxis.CreateForDistance(12.3, 300, 80);

        // Assert
        Assert.Equal(12.3, axis.Maximum);
        Assert.Equal([0, 5, 10], axis.Ticks);
        Assert.Equal(0, axis.TickDecimals);
    }

    [Fact]
    public void CreateForDistance_ShouldUseDecimals_WhenDistanceIsShort()
    {
        // Act
        var axis = ElevationProfileAxis.CreateForDistance(0.7, 700, 80);

        // Assert
        Assert.Equal([0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7], axis.Ticks);
        Assert.Equal(1, axis.TickDecimals);
    }

    [Theory]
    [InlineData(0.00001)]
    [InlineData(0.0123)]
    [InlineData(1)]
    [InlineData(999.99)]
    [InlineData(40000)]
    public void CreateForDistance_ShouldKeepMinimumTickSpacing(double distanceKm)
    {
        foreach (var actPixels in new[] { 100.0, 555.0, 4000.0 })
        {
            // Act
            var axis = ElevationProfileAxis.CreateForDistance(distanceKm, actPixels, 80);

            // Assert
            Assert.Equal(0, axis.Ticks[0]);
            Assert.InRange(axis.Ticks[^1], 0, distanceKm * 1.000001);
            for (var loop = 1; loop < axis.Ticks.Count; loop++)
            {
                var spacing = axis.GetRelativePosition(axis.Ticks[loop] - axis.Ticks[loop - 1]) * actPixels;
                Assert.True(spacing >= 79.999, $"Spacing was {spacing}");
            }
        }
    }

    [Fact]
    public void CreateForDistance_ShouldNotDivideByZero_WhenDistanceIsZero()
    {
        // Act
        var axis = ElevationProfileAxis.CreateForDistance(0, 500, 80);

        // Assert
        Assert.Equal([0], axis.Ticks);
        Assert.Equal(0, axis.GetRelativePosition(0));
    }
}
