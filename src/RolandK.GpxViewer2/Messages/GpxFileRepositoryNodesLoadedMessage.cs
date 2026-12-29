using RolandK.GpxViewer2.Services.GpxFileStore;
using RolandK.InProcessMessaging;

namespace RolandK.GpxViewer2.Messages;

[InProcessMessage]
public record GpxFileRepositoryNodesLoadedMessage(
    IReadOnlyList<GpxFileRepositoryNode> Nodes);
