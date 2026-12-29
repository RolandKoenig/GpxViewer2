using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using RolandK.GpxViewer2.Controls;
using RolandK.GpxViewer2.Messages;
using RolandK.GpxViewer2.UseCases;
using RolandK.GpxViewer2.Util;
using RolandK.GpxViewer2.Views.Maps;

namespace RolandK.GpxViewer2.Views;

public partial class MapViewModel : OwnViewModelBase, INavigationTarget
{
    public static readonly MapViewModel EmptyViewModel = new();

    private IMapsViewService? _attachedMapsViewService;

    /// <inheritdoc />
    public string Title { get; } = "Map";

    /// <inheritdoc />
    public Control CreateViewInstance()
    {
        return new MapView();
    }

    [RelayCommand]
    private void ZoomToSelection()
    {
        this.WrapWithErrorHandling(() =>
        {
            var srvMap = this.GetViewService<IMapsViewService>();
            var selectedTours = srvMap.GetSelectedGpxTours();
            if (selectedTours.Count == 0)
            { return; }

            using var scope = this.GetScopedService(out ZoomToGpxToursUseCase useCase);
            useCase.ZoomToGpxTours(selectedTours);
        });
    }

    [RelayCommand]
    private void ZoomOut()
    {
        this.WrapWithErrorHandling(() =>
        {
            var srvMap = this.GetViewService<IMapsViewService>();

            var allTours = srvMap.GetAvailableGpxTours();
            if (allTours.Count > 0)
            {
                srvMap.ZoomToTours(allTours);
            }
            else
            {
                srvMap.ZoomToDefaultLocation();
            }
        });
    }

    private void OnAttachedMapsViewService_RouteClicked(object? sender, RouteClickedEventArgs e)
    {
        this.WrapWithErrorHandling(() =>
        {
            using var scope = this.GetScopedService(out SelectGpxToursUseCase useCase);

            if (e.ClickedGpxTour == null)
            {
                useCase.SelectGpxTours([], false);
                return;
            }

            useCase.SelectGpxTours([e.ClickedGpxTour], false);
        });
    }

    private void OnAttachedMapsViewService_RouteDoubleClicked(object? sender, RouteClickedEventArgs e)
    {
        if (e.ClickedGpxTour == null)
        {
            return;
        }

        this.WrapWithErrorHandling(() =>
        {
            using var scope = this.GetScopedService(out SelectGpxToursUseCase useCase);
            useCase.SelectGpxTours(
                [e.ClickedGpxTour],
                true);
        });
    }

    public void OnMessageReceived(GpxFileRepositoryNodesLoadedMessage message)
    {
        var srvMaps = this.GetViewService<IMapsViewService>();

        foreach (var actNode in message.Nodes)
        {
            srvMaps.AddAvailableGpxTours(actNode.GetAssociatedToursDeep());
        }
    }

    public void OnMessageReceived(GpxToursSelectedMessage message)
    {
        var srvMaps = this.GetViewService<IMapsViewService>();
        srvMaps.SetSelectedGpxTours(message.GpxTours);
    }

    public void OnMessageReceived(TourConfigurationStateChangedMessage message)
    {
        var srvMaps = this.GetViewService<IMapsViewService>();
        srvMaps.UpdateGpxTourVisualization();
    }

    public void OnMessageReceived(GpxFileRepositoryNodesRemovedMessage message)
    {
        var srvMaps = this.GetViewService<IMapsViewService>();

        foreach (var actNode in message.Nodes)
        {
            srvMaps.RemoveAvailableGpxTours(actNode.GetAssociatedToursDeep());
        }
    }

    public void OnMessageReceived(ZoomToGpxToursRequestMessage message)
    {
        var srvMap = this.GetViewService<IMapsViewService>();
        srvMap.ZoomToTours(message.Tours);
    }

    /// <inheritdoc />
    protected override void OnAssociatedViewChanged(object? associatedView)
    {
        base.OnAssociatedViewChanged(associatedView);

        if (_attachedMapsViewService != null)
        {
            _attachedMapsViewService.RouteClicked -= OnAttachedMapsViewService_RouteClicked;
            _attachedMapsViewService.RouteDoubleClicked -= OnAttachedMapsViewService_RouteDoubleClicked;
            _attachedMapsViewService = null;
        }

        if (associatedView is IMapsViewService attachedMapsViewService)
        {
            _attachedMapsViewService = attachedMapsViewService;
            _attachedMapsViewService.RouteClicked += OnAttachedMapsViewService_RouteClicked;
            _attachedMapsViewService.RouteDoubleClicked += OnAttachedMapsViewService_RouteDoubleClicked;
        }
    }
}
