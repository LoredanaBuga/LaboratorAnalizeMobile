using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class PacientiPage : ContentPage
{
    private readonly IPacientService _service;
    private readonly IAuthService _auth;

    public PacientiPage(IPacientService service, IAuthService auth)
    {
        InitializeComponent();
        _service = service;
        _auth = auth;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var all = await _service.GetAllAsync();

        if (_auth.Role == UserRole.Pacient && _auth.PacientId.HasValue)
        {
            AddPacientBtn.IsVisible = false; // pacient nu adaugă pacienți
            PacientiCollection.ItemsSource = all.Where(p => p.ID == _auth.PacientId.Value).ToList();
        }
        else
        {
            AddPacientBtn.IsVisible = true;
            PacientiCollection.ItemsSource = all;
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (_auth.Role == UserRole.Pacient) return;
        await Navigation.PushAsync(new PacientEditPage(_service));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as Pacient;
        if (selected == null) return;

        PacientiCollection.SelectedItem = null;

        // pacient nu editează pacienți
        if (_auth.Role == UserRole.Pacient) return;

        await Navigation.PushAsync(new PacientEditPage(_service, selected));
    }
}
