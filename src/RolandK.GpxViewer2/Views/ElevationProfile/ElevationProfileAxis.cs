namespace RolandK.GpxViewer2.Views.ElevationProfile;

/// <summary>
/// Range and tick positions of an axis. An axis always starts at 0.
/// </summary>
public class ElevationProfileAxis
{
    private const double MIN_ELEVATION_RANGE_M = 1000;
    private const double ELEVATION_RANGE_STEP_M = 500;
    private const int MAX_DECIMALS = 15;

    // Compensates floating point inaccuracy
    private const double TOLERANCE = 1e-9;

    public double Maximum { get; }

    public IReadOnlyList<double> Ticks { get; }

    /// <summary>
    /// Count of decimals needed to display the tick values.
    /// </summary>
    public int TickDecimals { get; }

    private ElevationProfileAxis(double maximum, double availablePixels, double minTickSpacingPixels)
    {
        this.Maximum = double.IsFinite(maximum) && maximum > 0 ? maximum : 0;
        if ((this.Maximum <= 0) || (availablePixels <= 0))
        {
            this.Ticks = [0.0];
            return;
        }

        var tickStep = GetTickStep(this.Maximum * minTickSpacingPixels / availablePixels);
        this.TickDecimals = Math.Clamp(
            (int)-Math.Floor(Math.Log10(tickStep) + TOLERANCE), 0, MAX_DECIMALS);

        var lastTickIndex = (int)Math.Floor(this.Maximum / tickStep + TOLERANCE);
        var ticks = new double[lastTickIndex + 1];
        for (var loop = 0; loop < ticks.Length; loop++)
        {
            ticks[loop] = Math.Round(loop * tickStep, this.TickDecimals);
        }
        this.Ticks = ticks;
    }

    public static ElevationProfileAxis CreateForElevation(
        double maxElevationM, double availablePixels, double minTickSpacingPixels)
    {
        var maximum = Math.Max(
            MIN_ELEVATION_RANGE_M,
            Math.Ceiling(maxElevationM / ELEVATION_RANGE_STEP_M) * ELEVATION_RANGE_STEP_M);
        return new ElevationProfileAxis(maximum, availablePixels, minTickSpacingPixels);
    }

    public static ElevationProfileAxis CreateForDistance(
        double totalDistanceKm, double availablePixels, double minTickSpacingPixels)
    {
        return new ElevationProfileAxis(totalDistanceKm, availablePixels, minTickSpacingPixels);
    }

    /// <summary>
    /// Gets the relative position (0 to 1) of the given value on the axis. The result is outside
    /// of this range, if the value is outside of the axis.
    /// </summary>
    public double GetRelativePosition(double value)
    {
        return this.Maximum > 0 ? value / this.Maximum : 0;
    }

    /// <summary>
    /// Gets the smallest step of 1 / 2 / 5 x 10^n which is not below the given minimum.
    /// </summary>
    private static double GetTickStep(double minStep)
    {
        var magnitude = Math.Pow(10, Math.Floor(Math.Log10(minStep)));
        var factor = minStep / magnitude;
        return factor switch
        {
            <= 1 + TOLERANCE => magnitude,
            <= 2 + TOLERANCE => 2 * magnitude,
            <= 5 + TOLERANCE => 5 * magnitude,
            _ => 10 * magnitude
        };
    }
}
