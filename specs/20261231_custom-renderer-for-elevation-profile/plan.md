# Plan: Custom renderer for the elevation profile

## Goal
Replace LiveCharts2 with our own control, drawn with Avalonia's `DrawingContext`. See [issue.md](issue.md).

## Decisions
Clarified:

| Topic | Decision |
|---|---|
| Hover | Tooltip with crosshair: vertical line, marker and text (km / m) at the nearest point |
| Points without elevation | Skipped, neighbouring known elevations are connected. No elevation at all: no line |
| Gaps between track segments | Not counted. The X-axis maximum matches `LoadedGpxFileTourInfo.DistanceKm` |
| Look | 3px SteelBlue line with a semi-transparent SteelBlue fill down to the X-axis |

Defaults chosen for details the issue leaves open (please object if you disagree):
 - **Y-axis above 3000 m:** the maximum is rounded up to the next full 500 m (3120 m -> 3500 m)
 - **Elevations below 0 m:** clipped at the X-axis, because the axis start is fixed at 0. The tooltip shows the real value
 - **X-axis maximum:** exactly the tour distance, not rounded up. Labels are at round values (e.g. 0, 5, 10 km)
 - **No tour or multiple tours selected:** the diagram area stays empty
 - **Tour without any elevation:** axes and grid are shown, but no line and no tooltip
 - **Number format:** current culture, as there is no fixed culture elsewhere in the app

## Design
Data preparation, layout calculation and drawing are separated, so that everything except the drawing can be covered by plain unit tests.

New files in `src/RolandK.GpxViewer2/Views/ElevationProfile/` (same pattern as `Views/Maps/`):

| File | Responsibility |
|---|---|
| `ElevationProfilePoint.cs` | `readonly record struct` with `DistanceKm`, `ElevationM` |
| `ElevationProfileData.cs` | Immutable data: points per segment, `TotalDistanceKm`, `MaxElevationM`. Factory `FromTour(LoadedGpxFileTourInfo)` and `FindNearestPoint(distanceKm)` |
| `ElevationProfileAxis.cs` | Axis maximum and tick positions (steps of 1 / 2 / 5 x 10^n), based on range, available pixels and minimum label spacing |
| `ElevationProfileControl.cs` | Avalonia `Control`: rendering and pointer handling |

## Steps

### 1. Data preparation
 - Move the distance calculation from `ElevationProfileViewModel` to `ElevationProfileData.FromTour`
 - Reset the "last point" at the start of each segment, so that gaps are not counted
 - Points without elevation still add to the distance, but produce no profile point
 - `FindNearestPoint` uses a binary search, as recorded tracks can have many thousands of points

### 2. Axis calculation
 - Y: 0 to `max(3000, highest elevation rounded up to the next 500)`
 - X: 0 to `TotalDistanceKm`. A distance of 0 must not lead to a division by zero
 - Fewer ticks when there is little space (the area is resizable by a `GridSplitter`)
 - Decimals of X labels follow the tick step (e.g. `0.5 km` on short tours)

### 3. Control
 - Styled properties: `ProfileData`, `LineBrush`, `FillBrush`, `GridBrush`, `Foreground`, tooltip brushes. Register them with `AffectsRender`
 - Drawing order: grid lines -> fill -> line -> axis labels -> crosshair, marker and tooltip
 - Labels with units (`1000 m`, `10 km`). The left margin is calculated from the widest Y label
 - Line and fill are `StreamGeometry` objects per segment. Cache them and rebuild only when data or size changes, not on each pointer move
 - Clip line and fill to the plot area
 - Skip drawing if the control is too small for a plot area

### 4. Hover
 - `OnPointerMoved`: convert X to distance, find the nearest point, call `InvalidateVisual` only if the point changed
 - Clear on `OnPointerExited`, outside of the plot area and when `ProfileData` changes
 - Draw a transparent rectangle over the full bounds. Otherwise the pointer is only detected on drawn content
 - Keep the tooltip inside of the bounds: flip it to the left side of the crosshair near the right border

### 5. Integrate into view and view model
 - `ElevationProfileViewModel`: replace `ISeries[] Series` with `ElevationProfileData? ProfileData`. Selection logic stays as it is
 - `ElevationProfileView.axaml`: replace `lvc:CartesianChart` with the new control
 - Set grid, text and tooltip brushes by `DynamicResource` from the Fluent theme, so that light / dark switching works
 - `XamlNamespaceMappings.cs`: add the new namespace to `local-application-views`

### 6. Remove LiveCharts2
 - Remove `LiveChartsCore.SkiaSharpView.Avalonia` from `RolandK.GpxViewer2.csproj`
 - Remove the entry from `README.md` (line 22)
 - `Views/Maps/*StyleRenderer.cs` still use SkiaSharp, which we only reference transitively. Check that it is still resolved after the removal, and which version (`dotnet list package --include-transitive`)

### 7. Tests
Unit tests in `RolandK.GpxViewer2.Tests/Views/ElevationProfile/`:
 - `ElevationProfileDataTests`: accumulated distance, total equals `DistanceKm` with multiple segments, missing elevation at start / middle / end, no elevation at all, empty segment, nearest point (between points, before the first, after the last)
 - `ElevationProfileAxisTests`: maximum is 3000 for low tours, exactly 3000, above 3000, tick count for small and large sizes, very short and very long distances, distance 0

UI tests (headless) in `RolandK.GpxViewer2.UiTests/Tests/ElevationProfileControlTests.cs`:
 - Renders without exception: no data, no elevation, very small size
 - Hovered point is set on pointer move, and cleared on pointer exit and data change

The headless setup in `TestApp` doesn't render real pixels, so the look is verified manually.

### 8. Verification
 - `dotnet build RolandK.GpxViewer2.core.slnf`
 - `dotnet test RolandK.GpxViewer2.core.slnf`
 - Search for leftovers of `LiveCharts` in `/src` and `README.md`
 - Manual check in the app: light and dark theme, resizing, changed application zoom, tour above 3000 m, track with multiple segments, tooltip near all borders

## Out of scope
 - Zoom and scroll within the profile
 - Synchronizing the hovered point with the map
