using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using RolandK.GpxViewer2.Controls;
using RolandK.GpxViewer2.Messages;
using RolandK.GpxViewer2.Model;
using RolandK.GpxViewer2.Util;
using RolandK.GpxViewer2.Views.ElevationProfile;

namespace RolandK.GpxViewer2.Views;

public partial class ElevationProfileViewModel : OwnViewModelBase, INavigationTarget
{
    public static readonly ElevationProfileViewModel EmptyViewModel = new();

    private LoadedGpxFileTourInfo? _selectedTour;

    [ObservableProperty]
    private ElevationProfileData? _profileData;

    /// <inheritdoc />
    public string Title { get; } = "Elevation Profile";

    /// <inheritdoc />
    public Control CreateViewInstance()
    {
        return new ElevationProfileView();
    }

    private void OnMessageReceived(GpxToursSelectedMessage message)
    {
        if (message.GpxTours.Count != 1)
        {
            this.ProfileData = null;
            _selectedTour = null;
            return;
        }

        if (message.GpxTours[0] == _selectedTour)
        {
            return;
        }
        _selectedTour = message.GpxTours[0];

        this.ProfileData = ElevationProfileData.FromTour(_selectedTour);
    }
}
