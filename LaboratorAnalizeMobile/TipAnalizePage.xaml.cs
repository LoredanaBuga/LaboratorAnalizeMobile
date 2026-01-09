using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class TipAnalizePage : ContentPage
{
    private readonly ITipAnalizaService _service;
    private readonly PachetePage _pachetePage;
    private readonly ProgramariPage _programariPage;
    private readonly BuletinePage _buletinePage;
    private readonly PacientiPage _pacientiPage;
    private readonly IAuthService _auth;

    public TipAnalizePage(
        ITipAnalizaService service,
        PachetePage pachetePage,
        ProgramariPage programariPage,
        BuletinePage buletinePage,
        PacientiPage pacientiPage,
        IAuthService auth)
    {
        InitializeComponent();
        _service = service;
        _pachetePage = pachetePage;
        _programariPage = programariPage;
        _buletinePage = buletinePage;
        _pacientiPage = pacientiPage;
        _auth = auth;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var isPacient = _auth.Role == UserRole.Pacient;

        // Admin-only
        AddTipBtn.IsVisible = !isPacient;
        PacheteBtn.IsVisible = !isPacient;
        PacientiBtn.IsVisible = !isPacient;

        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        TipuriCollection.ItemsSource = await _service.GetAllAsync();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TipAnalizaEditPage(_service));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as TipAnaliza;
        if (selected == null) return;

        TipuriCollection.SelectedItem = null;

        // pacient: doar vede
        if (_auth.Role == UserRole.Pacient) return;

        await Navigation.PushAsync(new TipAnalizaEditPage(_service, selected));
    }

    private async void OnGoPacientiClicked(object sender, EventArgs e) => await Navigation.PushAsync(_pacientiPage);
    private async void OnGoProgramariClicked(object sender, EventArgs e) => await Navigation.PushAsync(_programariPage);
    private async void OnGoBuletineClicked(object sender, EventArgs e) => await Navigation.PushAsync(_buletinePage);
    private async void OnGoPacheteClicked(object sender, EventArgs e) => await Navigation.PushAsync(_pachetePage);

    // ✅ LOGOUT
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await _auth.LogoutAsync();

        var loginPage = IPlatformApplication.Current!.Services.GetRequiredService<LoginPage>();
        Application.Current!.MainPage = new NavigationPage(loginPage);
    }
}
