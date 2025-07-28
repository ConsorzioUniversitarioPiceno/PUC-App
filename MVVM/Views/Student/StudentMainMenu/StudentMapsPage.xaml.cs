using PUC.MVVM.ViewModels.StudentViewModels;
using Maui.GoogleMaps;
using PUC.MVVM.Models;


namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentMapsPage : ContentView
{
    public StudentMapsPage(StudentMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void Map_CameraIdled(object sender, Maui.GoogleMaps.CameraIdledEventArgs e)
    {
        var map = sender as Maui.GoogleMaps.Map;
        var pos = e.Position;

        if (BindingContext is StudentMainMenuVM vm)
        {
            if (pos.Zoom < SettingsM.ZoomMin)
            {
                map?.MoveCamera(CameraUpdateFactory.NewCameraPosition(
                    new CameraPosition(pos.Target, SettingsM.ZoomMin)));
                return;
            }
            else if (pos.Zoom > SettingsM.ZoomMax)
            {
                map?.MoveCamera(CameraUpdateFactory.NewCameraPosition(
                    new CameraPosition(pos.Target, SettingsM.ZoomMax)));
                return;
            }

            await vm.CameraMoved(pos.Target.Latitude.ToString(), pos.Target.Longitude.ToString());
        }

    }
}