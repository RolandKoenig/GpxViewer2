namespace RolandK.GpxViewer2.Views.Maps;

/// <summary>
/// A single arrow on a tour. Position is given in world coordinates, direction is a normalized vector.
/// </summary>
public readonly record struct DirectionArrow(double X, double Y, double DirectionX, double DirectionY);
