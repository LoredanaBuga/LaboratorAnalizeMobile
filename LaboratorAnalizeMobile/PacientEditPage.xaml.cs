using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile;

public partial class PacientEditPage : ContentPage
{
    private readonly IPacientService _service;
    private readonly Pacient? _editing;

    public PacientEditPage(IPacientService service)
    {
        InitializeComponent();
        _service = service;
        _editing = null;
        DeleteButton.IsVisible = false;
    }

    public PacientEditPage(IPacientService service, Pacient editing) : this(service)
    {
        _editing = editing;
        Title = "Editează pacient";
        DeleteButton.IsVisible = true;
        NumeEntry.Text = editing.Nume;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NumeEntry.Text))
        {
            await DisplayAlert("Eroare", "Completează numele.", "OK");
            return;
        }

        if (_editing == null)
        {
            await _service.AddAsync(new Pacient { Nume = NumeEntry.Text.Trim() });
        }
        else
        {
            _editing.Nume = NumeEntry.Text.Trim();
            await _service.UpdateAsync(_editing);
        }

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_editing == null) return;
        await _service.DeleteAsync(_editing.ID);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
