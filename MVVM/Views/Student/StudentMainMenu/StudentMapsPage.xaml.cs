using Maui.GoogleMaps;
using PUC.MVVM.Models;
using PUC.MVVM.ViewModels.StudentViewModels;
using System.Collections.Specialized;


namespace PUC.MVVM.Views.Student.StudentMainMenu;

public partial class StudentMapsPage : ContentView
{
    public StudentMapsPage(StudentMainMenuVM viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        GoogleMapView.Loaded += (_, _) => WirePins(); 
    }

    private void WirePins()
    {
        if (BindingContext is not StudentMainMenuVM vm) return;

        if(vm.Studente.PinsList is null || !vm.Studente.PinsList.Any()) return;

        SyncPins(vm.Studente.PinsList);

        // listener unico per tutti i futuri cambi
        vm.Studente.PinsList.CollectionChanged -= PinsChanged;
        vm.Studente.PinsList.CollectionChanged += PinsChanged;
    }

    private void SyncPins(IEnumerable<Pin> pins)
    {
        GoogleMapView.Pins.Clear();
        foreach (var p in pins) GoogleMapView.Pins.Add(p);
    }

    private void PinsChanged(object? s, NotifyCollectionChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (e.NewItems != null)
                foreach (Pin p in e.NewItems!) GoogleMapView.Pins.Add(p);
            if (e.OldItems != null)
                foreach (Pin p in e.OldItems!) GoogleMapView.Pins.Remove(p);
        });
    }

    private async void Map_CameraIdled(object sender, Maui.GoogleMaps.CameraIdledEventArgs e)
    {
        var pos = e.Position;

        if (BindingContext is StudentMainMenuVM vm)
        {
            await vm.CameraMoved(pos.Target.Latitude.ToString(), pos.Target.Longitude.ToString());
        }

    }

    private async void GoogleMapView_PinClicked(object sender, Maui.GoogleMaps.PinClickedEventArgs e)
    {
        e.Handled = true; 

        var pin = e.Pin;

        if (BindingContext is StudentMainMenuVM vm)
        {
            await vm.ShowInfoView(pin);
        }
    }
}