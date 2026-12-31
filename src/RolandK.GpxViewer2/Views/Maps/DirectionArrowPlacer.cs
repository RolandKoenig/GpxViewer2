using Mapsui;
using NetTopologySuite.Geometries;

namespace RolandK.GpxViewer2.Views.Maps;

/// <summary>
/// Calculates positions and directions of arrows along a line.
/// </summary>
public class DirectionArrowPlacer
{
    private const double MIN_SPACING_PIXELS = 100;
    private const double MIN_LINE_LENGTH_PIXELS = 40;

    // The direction is measured between two points before and after the arrow. This way
    // small zigzags in recorded tracks don't lead to wrong arrow directions.
    private const double DIRECTION_WINDOW_PIXELS = 8;

    private readonly Coordinate[] _lineCoordinates;
    private readonly double[] _distancesBetweenCoordinates;

    public DirectionArrowPlacer(Coordinate[] lineCoordinates)
    {
        _lineCoordinates = lineCoordinates;

        _distancesBetweenCoordinates = new double[lineCoordinates.Length];
        for (var loop = 1; loop < lineCoordinates.Length; loop++)
        {
            _distancesBetweenCoordinates[loop] = _distancesBetweenCoordinates[loop - 1] + lineCoordinates[loop - 1].Distance(lineCoordinates[loop]);
        }
    }

    /// <summary>
    /// Gets all arrows within the given extent.
    /// </summary>
    /// <param name="resolution">World units per pixel.</param>
    /// <param name="visibleExtent">The visible area in world coordinates.</param>
    public IEnumerable<DirectionArrow> GenerateArrows(double resolution, MRect visibleExtent)
    {
        if ((_lineCoordinates.Length < 2) ||
            !double.IsFinite(resolution) ||
            (resolution <= 0))
        {
            yield break;
        }

        var totalLength = _distancesBetweenCoordinates[^1];
        if (totalLength < MIN_LINE_LENGTH_PIXELS * resolution)
        {
            yield break;
        }

        // Spacing is always a power of two. So arrows keep their position while zooming, there
        // are just arrows added / removed in between.
        var spacing = Math.Pow(2, Math.Ceiling(Math.Log2(MIN_SPACING_PIXELS * resolution)));
        if (totalLength <= spacing)
        {
            if (this.TryCreateArrow(totalLength / 2, resolution, visibleExtent, out var singleArrow))
            {
                yield return singleArrow;
            }
            yield break;
        }

        for (var distance = spacing; distance < totalLength; distance += spacing)
        {
            if (this.TryCreateArrow(distance, resolution, visibleExtent, out var arrow))
            {
                yield return arrow;
            }
        }
    }

    private bool TryCreateArrow(double distance, double resolution, MRect visibleExtent, out DirectionArrow arrow)
    {
        arrow = default;

        var (x, y) = this.GetPosition(distance);
        if ((x < visibleExtent.MinX) || (x > visibleExtent.MaxX) ||
            (y < visibleExtent.MinY) || (y > visibleExtent.MaxY))
        {
            return false;
        }

        var window = DIRECTION_WINDOW_PIXELS * resolution;
        var (fromX, fromY) = this.GetPosition(distance - window);
        var (toX, toY) = this.GetPosition(distance + window);
        var directionX = toX - fromX;
        var directionY = toY - fromY;
        var directionLength = Math.Sqrt(directionX * directionX + directionY * directionY);

        // There is no meaningful direction at turning points
        if (directionLength < window * 0.5)
        {
            return false;
        }

        arrow = new DirectionArrow(x, y, directionX / directionLength, directionY / directionLength);
        return true;
    }

    private (double X, double Y) GetPosition(double distance)
    {
        distance = Math.Clamp(distance, 0, _distancesBetweenCoordinates[^1]);

        var index = Array.BinarySearch(_distancesBetweenCoordinates, distance);
        if (index >= 0)
        {
            return (_lineCoordinates[index].X, _lineCoordinates[index].Y);
        }

        var endIndex = ~index;
        var start = _lineCoordinates[endIndex - 1];
        var end = _lineCoordinates[endIndex];
        var factor = (distance - _distancesBetweenCoordinates[endIndex - 1]) / (_distancesBetweenCoordinates[endIndex] - _distancesBetweenCoordinates[endIndex - 1]);
        return (
            start.X + (end.X - start.X) * factor,
            start.Y + (end.Y - start.Y) * factor);
    }
}
