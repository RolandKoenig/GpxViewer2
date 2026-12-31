using Mapsui;
using NetTopologySuite.Geometries;
using RolandK.GpxViewer2.Views.Maps;

namespace RolandK.GpxViewer2.Tests.Views.Maps;

public class DirectionArrowPlacerTests
{
    private static readonly MRect EVERYTHING = new(-100000, -100000, 100000, 100000);

    [Fact]
    public void GetArrows_ShouldFollowLineDirection_WhenLineHasACorner()
    {
        // Arrange
        var path = new DirectionArrowPlacer(
            [new Coordinate(0, 0), new Coordinate(200, 0), new Coordinate(200, -200)]);

        // Act (spacing is 128)
        var arrows = path.GenerateArrows(1, EVERYTHING).ToArray();

        // Assert
        Assert.Collection(
            arrows,
            x => AssertArrow(new DirectionArrow(128, 0, 1, 0), x),
            x => AssertArrow(new DirectionArrow(200, -56, 0, -1), x),
            x => AssertArrow(new DirectionArrow(200, -184, 0, -1), x));
    }

    [Fact]
    public void GetArrows_ShouldPointInOppositeDirection_WhenLineIsReversed()
    {
        // Arrange
        var path = new DirectionArrowPlacer([new Coordinate(100, 0), new Coordinate(0, 0)]);

        // Act
        var arrow = Assert.Single(path.GenerateArrows(1, EVERYTHING));

        // Assert
        Assert.Equal(new DirectionArrow(50, 0, -1, 0), arrow);
    }

    [Fact]
    public void GetArrows_ShouldKeepExistingPositions_WhenZoomingIn()
    {
        // Arrange
        var path = new DirectionArrowPlacer([new Coordinate(0, 0), new Coordinate(5000, 0)]);

        // Act
        var before = path.GenerateArrows(4, EVERYTHING).ToArray();
        var after = path.GenerateArrows(2, EVERYTHING).ToArray();

        // Assert
        Assert.NotEmpty(before);
        Assert.True(after.Length > before.Length);
        Assert.Subset(after.ToHashSet(), before.ToHashSet());
    }

    [Fact]
    public void GetArrows_ShouldOnlyReturnVisibleArrows()
    {
        // Arrange
        var path = new DirectionArrowPlacer([new Coordinate(0, 0), new Coordinate(5000, 0)]);

        // Act
        var arrow = Assert.Single(path.GenerateArrows(1, new MRect(200, -50, 300, 50)));

        // Assert
        Assert.Equal(256, arrow.X);
    }

    [Fact]
    public void GetArrows_ShouldReturnNothing_WhenLineIsTooShortOnScreen()
    {
        // Arrange
        var path = new DirectionArrowPlacer([new Coordinate(0, 0), new Coordinate(100, 0)]);

        // Act / Assert
        Assert.Empty(path.GenerateArrows(10, EVERYTHING));
    }

    [Fact]
    public void GetArrows_ShouldReturnNothing_WhenAllPointsAreEqual()
    {
        // Arrange
        var path = new DirectionArrowPlacer([new Coordinate(5, 5), new Coordinate(5, 5)]);

        // Act / Assert
        Assert.Empty(path.GenerateArrows(1, EVERYTHING));
    }

    private static void AssertArrow(DirectionArrow expected, DirectionArrow actual)
    {
        Assert.Equal(expected.X, actual.X, 6);
        Assert.Equal(expected.Y, actual.Y, 6);
        Assert.Equal(expected.DirectionX, actual.DirectionX, 6);
        Assert.Equal(expected.DirectionY, actual.DirectionY, 6);
    }
}
