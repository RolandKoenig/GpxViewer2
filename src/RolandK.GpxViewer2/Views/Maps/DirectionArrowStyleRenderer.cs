using System.Runtime.CompilerServices;
using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Nts;
using Mapsui.Rendering;
using Mapsui.Rendering.Skia.SkiaStyles;
using Mapsui.Styles;
using NetTopologySuite.Geometries;
using SkiaSharp;

namespace RolandK.GpxViewer2.Views.Maps;

public class DirectionArrowStyleRenderer : ISkiaStyleRenderer
{
    private static readonly SKPath _arrowPath = CreateArrowPath();

    private static readonly SKPaint _outlinePaint = new()
    {
        Style = SKPaintStyle.Stroke,
        Color = new SKColor(40, 40, 40),
        StrokeWidth = 3,
        StrokeJoin = SKStrokeJoin.Round,
        IsAntialias = true
    };

    private static readonly SKPaint _fillPaint = new()
    {
        Style = SKPaintStyle.Fill,
        Color = SKColors.White,
        IsAntialias = true
    };

    // Geometries are replaced when the detail level changes, old entries get garbage collected then
    private readonly ConditionalWeakTable<LineString, DirectionArrowPlacer> _arrowPlacerCache = new();

    /// <inheritdoc />
    public bool Draw(
        SKCanvas canvas, Viewport viewport, ILayer layer, IFeature feature, IStyle style,
        RenderService renderService, long iteration)
    {
        if (feature is not GeometryFeature { Geometry: LineString lineString })
        {
            return false;
        }

        var arrowPlacer = _arrowPlacerCache.GetValue(lineString, static x => new DirectionArrowPlacer(x.Coordinates));
        foreach (var arrow in arrowPlacer.GenerateArrows(viewport.Resolution, viewport.ToExtent()))
        {
            var (x, y) = viewport.WorldToScreenXY(arrow.X, arrow.Y);
            var (targetX, targetY) = viewport.WorldToScreenXY(
                arrow.X + arrow.DirectionX * viewport.Resolution,
                arrow.Y + arrow.DirectionY * viewport.Resolution);
            var angle = Math.Atan2(targetY - y, targetX - x);

            canvas.Save();
            canvas.Translate((float)x, (float)y);
            canvas.RotateRadians((float)angle);
            canvas.DrawPath(_arrowPath, _outlinePaint);
            canvas.DrawPath(_arrowPath, _fillPaint);
            canvas.Restore();
        }

        return true;
    }

    /// <summary>
    /// Creates an arrow head pointing to the right.
    /// </summary>
    private static SKPath CreateArrowPath()
    {
        using var builder = new SKPathBuilder();
        builder.MoveTo(7, 0);
        builder.LineTo(-5, -5.5f);
        builder.LineTo(-2, 0);
        builder.LineTo(-5, 5.5f);
        builder.Close();
        return builder.Detach();
    }
}
