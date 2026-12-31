using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Rendering;
using Mapsui.Rendering.Skia.SkiaStyles;
using Mapsui.Styles;
using SkiaSharp;

namespace RolandK.GpxViewer2.Views.Maps;

/// <summary>
/// Renders start (green) and destination (checkered) flags. The flags point to opposite sides, so
/// both are visible on round trips where start and destination are at the same location.
/// </summary>
public class TourMarkerStyleRenderer : ISkiaStyleRenderer
{
    private const float POLE_HEIGHT = 28;
    private const float CELL_SIZE = 4;
    private const int CELLS_X = 5;
    private const int CELLS_Y = 3;

    private static readonly SKColor s_darkColor = new(40, 40, 40);

    private static readonly SKPaint s_outlinePaint = new()
    {
        Style = SKPaintStyle.Stroke,
        Color = s_darkColor,
        StrokeWidth = 2,
        StrokeJoin = SKStrokeJoin.Round,
        StrokeCap = SKStrokeCap.Round,
        IsAntialias = true
    };

    private static readonly SKPaint s_darkPaint = CreateFillPaint(s_darkColor);
    private static readonly SKPaint s_whitePaint = CreateFillPaint(SKColors.White);
    private static readonly SKPaint s_startPaint = CreateFillPaint(new SKColor(0, 170, 60));

    /// <inheritdoc />
    public bool Draw(
        SKCanvas canvas, Viewport viewport, ILayer layer, IFeature feature, IStyle style,
        RenderService renderService, long iteration)
    {
        if ((feature is not PointFeature pointFeature) ||
            (style is not TourMarkerStyle markerStyle))
        {
            return false;
        }

        var (x, y) = viewport.WorldToScreenXY(pointFeature.Point.X, pointFeature.Point.Y);

        canvas.Save();
        canvas.Translate((float)x, (float)y);

        const float flagWidth = CELLS_X * CELL_SIZE;
        const float flagHeight = CELLS_Y * CELL_SIZE;
        if (markerStyle.MarkerType == TourMarkerType.Start)
        {
            var flagRect = SKRect.Create(-flagWidth, -POLE_HEIGHT, flagWidth, flagHeight);
            canvas.DrawRect(flagRect, s_startPaint);
            canvas.DrawRect(flagRect, s_outlinePaint);
        }
        else
        {
            var flagRect = SKRect.Create(0, -POLE_HEIGHT, flagWidth, flagHeight);
            canvas.DrawRect(flagRect, s_whitePaint);
            for (var cellX = 0; cellX < CELLS_X; cellX++)
            {
                for (var cellY = cellX % 2; cellY < CELLS_Y; cellY += 2)
                {
                    canvas.DrawRect(
                        SKRect.Create(cellX * CELL_SIZE, -POLE_HEIGHT + cellY * CELL_SIZE, CELL_SIZE, CELL_SIZE),
                        s_darkPaint);
                }
            }
            canvas.DrawRect(flagRect, s_outlinePaint);
        }

        canvas.DrawLine(0, 0, 0, -POLE_HEIGHT, s_outlinePaint);
        canvas.DrawCircle(0, 0, 4, s_whitePaint);
        canvas.DrawCircle(0, 0, 4, s_outlinePaint);

        canvas.Restore();

        return true;
    }

    private static SKPaint CreateFillPaint(SKColor color)
    {
        return new SKPaint
        {
            Style = SKPaintStyle.Fill,
            Color = color,
            IsAntialias = true
        };
    }
}
