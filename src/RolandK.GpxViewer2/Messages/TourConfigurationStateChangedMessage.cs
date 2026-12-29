using RolandK.GpxViewer2.Model;
using RolandK.InProcessMessaging;

namespace RolandK.GpxViewer2.Messages;

[InProcessMessage]
public record TourConfigurationStateChangedMessage(
    IReadOnlyList<LoadedGpxFileTourInfo> Tours, bool DataChanged);
