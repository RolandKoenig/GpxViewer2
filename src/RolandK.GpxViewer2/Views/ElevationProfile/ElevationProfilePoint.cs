namespace RolandK.GpxViewer2.Views.ElevationProfile;

/// <summary>
/// A single point of the elevation profile with a known elevation.
/// </summary>
public readonly record struct ElevationProfilePoint(double DistanceKm, double ElevationM);
