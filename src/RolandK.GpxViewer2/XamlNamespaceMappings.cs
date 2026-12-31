using Avalonia.Metadata;

// Common XAML namespace (things like MarkupExtensions, Converters, etc.)
[assembly: XmlnsPrefix("local-application-common", "c")]
[assembly: XmlnsDefinition(
    "local-application-common",
    "RolandK.GpxViewer2.MarkupExtensions")]
[assembly: XmlnsDefinition(
    "local-application-common",
    "RolandK.GpxViewer2.Controls")]

// View XAML namespace (for Views / ViewModels only)
[assembly: XmlnsPrefix("local-application-views", "v")]
[assembly: XmlnsDefinition(
    "local-application-views",
    "RolandK.GpxViewer2")]
[assembly: XmlnsDefinition(
    "local-application-views",
    "RolandK.GpxViewer2.Views")]
[assembly: XmlnsDefinition(
    "local-application-views",
    "RolandK.GpxViewer2.Views.RouteSelection")]
[assembly: XmlnsDefinition(
    "local-application-views",
    "RolandK.GpxViewer2.Views.ElevationProfile")]
