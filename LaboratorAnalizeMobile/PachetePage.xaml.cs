using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class PachetePage : ContentPage
{
    private readonly IPachetAnalizeService _pachetService;
    private readonly ITipAnalizaService _tipService;

    public PachetePage(IPachetAnalizeService pachetService, ITipAnalizaService tipService)
    {
        InitializeComponent();
        _pachetService = pachetService;
        _tipService = tipService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        PacheteCollection.ItemsSource = await _pachetService.GetAllAsync();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PachetEditPage(_pachetService, _tipService));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as PachetAnalize;
        if (selected == null) return;

        PacheteCollection.SelectedItem = null;

        await Navigation.PushAsync(new PachetEditPage(_pachetService, _tipService, selected));
    }
}
