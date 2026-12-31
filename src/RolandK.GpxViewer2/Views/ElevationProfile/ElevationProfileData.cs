using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Util;

namespace RolandK.GpxViewer2.Views.ElevationProfile;

/// <summary>
/// Immutable data of an elevation profile.
/// </summary>
public class ElevationProfileData
{
    // All points of all segments, ordered by distance
    private readonly ElevationProfilePoint[] _allPoints;

    /// <summary>
    /// The points per segment. Segments without any known elevation are not contained.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<ElevationProfilePoint>> Segments { get; }

    public double TotalDistanceKm { get; }

    /// <summary>
    /// The highest elevation, or 0 if there is no known elevation.
    /// </summary>
    public double MaxElevationM { get; }

    private ElevationProfileData(
        IReadOnlyList<IReadOnlyList<ElevationProfilePoint>> segments,
        double totalDistanceKm)
    {
        _allPoints = segments.SelectMany(x => x).ToArray();

        this.Segments = segments;
        this.TotalDistanceKm = totalDistanceKm;
        this.MaxElevationM = _allPoints.Length > 0 ? _allPoints.Max(x => x.ElevationM) : 0.0;
    }

    public static ElevationProfileData FromTour(LoadedGpxFileTourInfo tour)
    {
        var segments = new List<IReadOnlyList<ElevationProfilePoint>>(tour.Segments.Count);
        var distanceM = 0.0;
        foreach (var actSegment in tour.Segments)
        {
            var profilePoints = new List<ElevationProfilePoint>(actSegment.Points.Count);
            for (var loop = 0; loop < actSegment.Points.Count; loop++)
            {
                var actPoint = actSegment.Points[loop];

                // Gaps between segments are not counted, same as in LoadedGpxFileTourInfo.DistanceKm
                if (loop > 0)
                {
                    distanceM += GeoCalculator.CalculateDistanceMeters(actSegment.Points[loop - 1], actPoint);
                }

                if (actPoint.Elevation is { } elevation && double.IsFinite(elevation))
                {
                    profilePoints.Add(new ElevationProfilePoint(distanceM / 1000.0, elevation));
                }
            }

            if (profilePoints.Count > 0)
            {
                segments.Add(profilePoints);
            }
        }

        return new ElevationProfileData(segments, distanceM / 1000.0);
    }

    /// <summary>
    /// Finds the point which is nearest to the given distance. Returns null, if there are no points.
    /// </summary>
    public ElevationProfilePoint? FindNearestPoint(double distanceKm)
    {
        if (_allPoints.Length == 0) { return null; }

        // Binary search for the first point which is not before the given distance
        var low = 0;
        var high = _allPoints.Length;
        while (low < high)
        {
            var middle = low + (high - low) / 2;
            if (_allPoints[middle].DistanceKm < distanceKm) { low = middle + 1; }
            else { high = middle; }
        }

        if (low == 0) { return _allPoints[0]; }
        if (low == _allPoints.Length) { return _allPoints[^1]; }

        var before = _allPoints[low - 1];
        var after = _allPoints[low];
        return distanceKm - before.DistanceKm <= after.DistanceKm - distanceKm ? before : after;
    }
}
