using Avalonia.Controls.Chrome;
using Avalonia.Headless.XUnit;
using RolandK.GpxViewer2.UiTestToolkit.Actions;
using RolandK.GpxViewer2.UiTestToolkit.Locators;
using NSubstitute;

namespace RolandK.GpxViewer2.UiTests.Tests;

public class MainWindowTests
{
    public MainWindowTests()
    {
        TestApp.Reset();
    }
    
    [AvaloniaFact]
    public void MainWindow_has_correct_title()
    {
        // Arrange
        var mainWindow = new MainWindow();
        mainWindow.Show();
        
        // Assert
        Assert.NotNull(mainWindow.Title);
        Assert.StartsWith(mainWindow.Title, "RolandK GPXviewer 2");
    }

    [AvaloniaFact]
    public void MainWindow_hides_only_the_title_of_the_drawn_title_bar()
    {
        // Arrange
        var mainWindow = new MainWindow();
        mainWindow.Show();

        // Assert
        // The title is rendered by our own CustomTitleArea
        Assert.Equal(
            TitleBarDecorations.All & ~TitleBarDecorations.Title & ~TitleBarDecorations.FullScreenButton,
            WindowDrawnDecorations.GetTitleBarDecorations(mainWindow));
    }

    [AvaloniaTheory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task MainWindow_main_menu_bar_visibility(bool isOnMac, bool expectedVisibility)
    {
        // Arrange
        TestApp.OsCheckerMock.IsOnMacOS().Returns(isOnMac);
        
        var mainWindow = new MainWindow();
        mainWindow.Show();
        
        // Assert
        var mainMenu = await mainWindow
            .LocateByTestId("MainMenu", LocatorOptions.Default with { IncludeInvisible = true })
            .GetSingleAsync();
        Assert.Equal(expectedVisibility, mainMenu.IsVisible);
    }
}