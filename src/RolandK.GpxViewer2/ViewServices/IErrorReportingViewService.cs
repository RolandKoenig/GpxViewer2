using RolandK.AvaloniaExtensions.ViewServices.Base;

namespace RolandK.GpxViewer2.ViewServices;

public interface IErrorReportingViewService : IViewService
{
    Task ShowErrorDialogAsync(Exception exception);
}
