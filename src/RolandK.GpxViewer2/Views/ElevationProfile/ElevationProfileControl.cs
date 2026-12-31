using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace RolandK.GpxViewer2.Views.ElevationProfile;

/// <summary>
/// Renders an elevation profile as XY diagram (distance in km, elevation in meters).
/// </summary>
public class ElevationProfileControl : Control
{
    private const double LINE_THICKNESS = 3;
    private const double MARKER_RADIUS = 5;
    private const double LABEL_MARGIN = 6;
    private const double MIN_PLOT_SIZE = 10;
    private const double TOOLTIP_OFFSET = 10;
    private const double TOOLTIP_PADDING = 6;
    private const double TOOLTIP_CORNER_RADIUS = 3;

    // Minimum space between two ticks, relative to the font size
    private const double MIN_TICK_SPACING_X_FACTOR = 7;
    private const double MIN_TICK_SPACING_Y_FACTOR = 2.5;

    public static readonly StyledProperty<ElevationProfileData?> ProfileDataProperty =
        AvaloniaProperty.Register<ElevationProfileControl, ElevationProfileData?>(nameof(ProfileData));

    public static readonly StyledProperty<IBrush?> LineBrushProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(LineBrush), Brushes.SteelBlue);

    public static readonly StyledProperty<IBrush?> FillBrushProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(FillBrush), new ImmutableSolidColorBrush(Colors.SteelBlue, 0.3));

    public static readonly StyledProperty<IBrush?> GridBrushProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(GridBrush), Brushes.LightGray);

    public static readonly StyledProperty<IBrush?> TooltipBackgroundProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(TooltipBackground), Brushes.White);

    public static readonly StyledProperty<IBrush?> TooltipForegroundProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(TooltipForeground), Brushes.Black);

    public static readonly StyledProperty<IBrush?> TooltipBorderBrushProperty =
        AvaloniaProperty.Register<ElevationProfileControl, IBrush?>(
            nameof(TooltipBorderBrush), Brushes.Gray);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<ElevationProfileControl>();

    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        TextElement.FontFamilyProperty.AddOwner<ElevationProfileControl>();

    public static readonly StyledProperty<double> FontSizeProperty =
        TextElement.FontSizeProperty.AddOwner<ElevationProfileControl>();

    // Cached until data, size or text properties change. So nothing is recalculated on pointer moves.
    private PlotLayout? _layout;

    public ElevationProfileData? ProfileData
    {
        get => this.GetValue(ProfileDataProperty);
        set => this.SetValue(ProfileDataProperty, value);
    }

    public IBrush? LineBrush
    {
        get => this.GetValue(LineBrushProperty);
        set => this.SetValue(LineBrushProperty, value);
    }

    public IBrush? FillBrush
    {
        get => this.GetValue(FillBrushProperty);
        set => this.SetValue(FillBrushProperty, value);
    }

    public IBrush? GridBrush
    {
        get => this.GetValue(GridBrushProperty);
        set => this.SetValue(GridBrushProperty, value);
    }

    public IBrush? TooltipBackground
    {
        get => this.GetValue(TooltipBackgroundProperty);
        set => this.SetValue(TooltipBackgroundProperty, value);
    }

    public IBrush? TooltipForeground
    {
        get => this.GetValue(TooltipForegroundProperty);
        set => this.SetValue(TooltipForegroundProperty, value);
    }

    public IBrush? TooltipBorderBrush
    {
        get => this.GetValue(TooltipBorderBrushProperty);
        set => this.SetValue(TooltipBorderBrushProperty, value);
    }

    public IBrush? Foreground
    {
        get => this.GetValue(ForegroundProperty);
        set => this.SetValue(ForegroundProperty, value);
    }

    public FontFamily FontFamily
    {
        get => this.GetValue(FontFamilyProperty);
        set => this.SetValue(FontFamilyProperty, value);
    }

    public double FontSize
    {
        get => this.GetValue(FontSizeProperty);
        set => this.SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// The point which is currently highlighted by the crosshair.
    /// </summary>
    public ElevationProfilePoint? HoveredPoint { get; private set; }

    static ElevationProfileControl()
    {
        AffectsRender<ElevationProfileControl>(
            ProfileDataProperty,
            LineBrushProperty,
            FillBrushProperty,
            GridBrushProperty,
            TooltipBackgroundProperty,
            TooltipForegroundProperty,
            TooltipBorderBrushProperty,
            ForegroundProperty,
            FontFamilyProperty,
            FontSizeProperty);
    }

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // The pointer is only detected on drawn content
        context.FillRectangle(Brushes.Transparent, new Rect(this.Bounds.Size));

        var layout = this.GetOrCreateLayout();
        if (layout == null) { return; }

        this.RenderGridLines(context, layout);
        this.RenderProfile(context, layout);
        RenderAxisLabels(context, layout);

        if (this.HoveredPoint is { } hoveredPoint)
        {
            this.RenderHoveredPoint(context, layout, hoveredPoint);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ProfileDataProperty)
        {
            _layout = null;
            this.SetHoveredPoint(null);
        }
        else if ((change.Property == BoundsProperty) ||
                 (change.Property == ForegroundProperty) ||
                 (change.Property == FontFamilyProperty) ||
                 (change.Property == FontSizeProperty))
        {
            _layout = null;
        }
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        var layout = this.GetOrCreateLayout();
        var position = e.GetPosition(this);
        if ((layout == null) || !layout.PlotArea.Contains(position))
        {
            this.SetHoveredPoint(null);
            return;
        }

        var distanceKm = (position.X - layout.PlotArea.X) / layout.PlotArea.Width * layout.XAxis.Maximum;
        this.SetHoveredPoint(layout.Data.FindNearestPoint(distanceKm));
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);

        this.SetHoveredPoint(null);
    }

    private void SetHoveredPoint(ElevationProfilePoint? point)
    {
        if (this.HoveredPoint == point) { return; }

        this.HoveredPoint = point;
        this.InvalidateVisual();
    }

    private void RenderGridLines(DrawingContext context, PlotLayout layout)
    {
        var pen = new Pen(this.GridBrush);
        var plotArea = layout.PlotArea;
        foreach (var actTick in layout.XAxis.Ticks)
        {
            var x = SnapToPixel(layout.GetX(actTick));
            context.DrawLine(pen, new Point(x, plotArea.Top), new Point(x, plotArea.Bottom));
        }
        foreach (var actTick in layout.YAxis.Ticks)
        {
            var y = SnapToPixel(layout.GetY(actTick));
            context.DrawLine(pen, new Point(plotArea.Left, y), new Point(plotArea.Right, y));
        }
    }

    private void RenderProfile(DrawingContext context, PlotLayout layout)
    {
        var linePen = new Pen(this.LineBrush, LINE_THICKNESS, lineJoin: PenLineJoin.Round);
        using (context.PushClip(layout.PlotArea))
        {
            foreach (var actGeometry in layout.FillGeometries)
            {
                context.DrawGeometry(this.FillBrush, null, actGeometry);
            }
            foreach (var actGeometry in layout.LineGeometries)
            {
                context.DrawGeometry(null, linePen, actGeometry);
            }
        }
    }

    private static void RenderAxisLabels(DrawingContext context, PlotLayout layout)
    {
        foreach (var (actText, actPosition) in layout.Labels)
        {
            context.DrawText(actText, actPosition);
        }
    }

    private void RenderHoveredPoint(DrawingContext context, PlotLayout layout, ElevationProfilePoint point)
    {
        var plotArea = layout.PlotArea;
        var x = layout.GetX(point.DistanceKm);
        var y = Math.Clamp(layout.GetY(point.ElevationM), plotArea.Top, plotArea.Bottom);

        // Crosshair and marker
        var crosshairX = SnapToPixel(x);
        context.DrawLine(
            new Pen(this.Foreground),
            new Point(crosshairX, plotArea.Top),
            new Point(crosshairX, plotArea.Bottom));
        context.DrawEllipse(
            this.LineBrush, new Pen(this.TooltipBackground, 2),
            new Point(x, y), MARKER_RADIUS, MARKER_RADIUS);

        // Tooltip
        var text = this.CreateText(
            string.Format(
                CultureInfo.CurrentCulture, "{0:F2} km / {1:F0} m",
                point.DistanceKm, point.ElevationM),
            this.TooltipForeground);
        var width = text.Width + 2 * TOOLTIP_PADDING;
        var height = text.Height + 2 * TOOLTIP_PADDING;

        var left = x + TOOLTIP_OFFSET;
        if (left + width > this.Bounds.Width)
        {
            left = x - TOOLTIP_OFFSET - width;
        }
        left = Math.Max(0, left);

        var top = Math.Max(0, Math.Min(y - TOOLTIP_OFFSET - height, this.Bounds.Height - height));

        context.DrawRectangle(
            this.TooltipBackground, new Pen(this.TooltipBorderBrush),
            new Rect(left, top, width, height),
            TOOLTIP_CORNER_RADIUS, TOOLTIP_CORNER_RADIUS);
        context.DrawText(text, new Point(left + TOOLTIP_PADDING, top + TOOLTIP_PADDING));
    }

    /// <summary>
    /// Gets the current layout. Returns null if there is nothing to display or not enough space.
    /// </summary>
    private PlotLayout? GetOrCreateLayout()
    {
        return _layout ??= this.TryCreateLayout();
    }

    private PlotLayout? TryCreateLayout()
    {
        var data = this.ProfileData;
        if (data == null) { return null; }

        var size = this.Bounds.Size;
        var textHeight = this.CreateText("0", this.Foreground).Height;

        // Vertical layout first, because the left margin depends on the labels of the Y-axis
        var plotTop = textHeight / 2 + 2;
        var plotHeight = size.Height - plotTop - textHeight - LABEL_MARGIN;
        if (plotHeight < MIN_PLOT_SIZE) { return null; }

        var yAxis = ElevationProfileAxis.CreateForElevation(
            data.MaxElevationM, plotHeight, this.FontSize * MIN_TICK_SPACING_Y_FACTOR);
        var yLabels = this.CreateTickLabels(yAxis, "m");

        var plotLeft = yLabels.Max(x => x.Width) + LABEL_MARGIN;
        var plotWidth = size.Width - plotLeft;
        if (plotWidth < MIN_PLOT_SIZE) { return null; }

        var xAxis = ElevationProfileAxis.CreateForDistance(
            data.TotalDistanceKm, plotWidth, this.FontSize * MIN_TICK_SPACING_X_FACTOR);
        var xLabels = this.CreateTickLabels(xAxis, "km");

        var layout = new PlotLayout(data, new Rect(plotLeft, plotTop, plotWidth, plotHeight), xAxis, yAxis);

        for (var loop = 0; loop < yLabels.Length; loop++)
        {
            layout.Labels.Add((
                yLabels[loop],
                new Point(
                    plotLeft - LABEL_MARGIN - yLabels[loop].Width,
                    layout.GetY(yAxis.Ticks[loop]) - yLabels[loop].Height / 2)));
        }
        for (var loop = 0; loop < xLabels.Length; loop++)
        {
            // Keep the last label inside of the bounds
            var x = Math.Min(
                layout.GetX(xAxis.Ticks[loop]) - xLabels[loop].Width / 2,
                size.Width - xLabels[loop].Width);
            layout.Labels.Add((
                xLabels[loop],
                new Point(x, layout.PlotArea.Bottom + LABEL_MARGIN)));
        }

        foreach (var actSegment in data.Segments)
        {
            // A single point is no line
            if (actSegment.Count < 2) { continue; }

            layout.LineGeometries.Add(CreateGeometry(layout, actSegment, false));
            layout.FillGeometries.Add(CreateGeometry(layout, actSegment, true));
        }

        return layout;
    }

    private FormattedText[] CreateTickLabels(ElevationProfileAxis axis, string unit)
    {
        var format = $"F{axis.TickDecimals}";
        return axis.Ticks
            .Select(x => this.CreateText(
                $"{x.ToString(format, CultureInfo.CurrentCulture)} {unit}",
                this.Foreground))
            .ToArray();
    }

    private FormattedText CreateText(string text, IBrush? foreground)
    {
        return new FormattedText(
            text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(this.FontFamily), this.FontSize, foreground);
    }

    private static StreamGeometry CreateGeometry(
        PlotLayout layout, IReadOnlyList<ElevationProfilePoint> points, bool closeToXAxis)
    {
        var geometry = new StreamGeometry();
        using var context = geometry.Open();

        context.BeginFigure(layout.GetPoint(points[0]), closeToXAxis);
        for (var loop = 1; loop < points.Count; loop++)
        {
            context.LineTo(layout.GetPoint(points[loop]));
        }

        if (closeToXAxis)
        {
            context.LineTo(new Point(layout.GetX(points[^1].DistanceKm), layout.PlotArea.Bottom));
            context.LineTo(new Point(layout.GetX(points[0].DistanceKm), layout.PlotArea.Bottom));
        }
        context.EndFigure(closeToXAxis);

        return geometry;
    }

    // Lines with a thickness of 1 are only sharp when placed in the middle of a pixel
    private static double SnapToPixel(double value) => Math.Floor(value) + 0.5;

    private class PlotLayout(
        ElevationProfileData data, Rect plotArea,
        ElevationProfileAxis xAxis, ElevationProfileAxis yAxis)
    {
        public ElevationProfileData Data { get; } = data;

        public Rect PlotArea { get; } = plotArea;

        public ElevationProfileAxis XAxis { get; } = xAxis;

        public ElevationProfileAxis YAxis { get; } = yAxis;

        public List<(FormattedText Text, Point Position)> Labels { get; } = [];

        public List<Geometry> LineGeometries { get; } = [];

        public List<Geometry> FillGeometries { get; } = [];

        public double GetX(double distanceKm)
            => this.PlotArea.Left + this.XAxis.GetRelativePosition(distanceKm) * this.PlotArea.Width;

        public double GetY(double elevationM)
            => this.PlotArea.Bottom - this.YAxis.GetRelativePosition(elevationM) * this.PlotArea.Height;

        public Point GetPoint(ElevationProfilePoint point)
            => new(this.GetX(point.DistanceKm), this.GetY(point.ElevationM));
    }
}
