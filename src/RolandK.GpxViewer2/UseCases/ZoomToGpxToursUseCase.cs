using RolandK.GpxViewer2.Messages;
using RolandK.GpxViewer2.Model;
using RolandK.InProcessMessaging;

namespace RolandK.GpxViewer2.UseCases;

public class ZoomToGpxToursUseCase(
    IInProcessMessagePublisher srvMessagePublisher)
{
    public void ZoomToGpxTours(
        IReadOnlyList<LoadedGpxFileTourInfo> gpxTours)
    {
        srvMessagePublisher.Publish(new ZoomToGpxToursRequestMessage(gpxTours));
    }
}
