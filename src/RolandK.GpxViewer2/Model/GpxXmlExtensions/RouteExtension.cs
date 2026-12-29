using System.Xml.Serialization;

namespace RolandK.GpxViewer2.Model.GpxXmlExtensions;

[XmlType("RouteExtension", Namespace = "http://gpxviewer.rolandk.net/")]
public class RouteExtension : TourExtension
{
}
