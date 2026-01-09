using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile;

public partial class TipAnalizaEditPage : ContentPage
{
    private readonly ITipAnalizaService _service;
    private readonly TipAnaliza? _editing;

    // ADD
    public TipAnalizaEditPage(ITipAnalizaService service)
    {
        InitializeComponent();
        _service = service;
        _editing = null;
        DeleteButton.IsVisible = false;
    }

    // EDIT
    public TipAnalizaEditPage(ITipAnalizaService service, TipAnaliza editing) : this(service)
    {
        _editing = editing;
        Title = "Editează analiză";

        DenumireEntry.Text = editing.Denumire;
        TipProbaEntry.Text = editing.TipProba;
        NemancatSwitch.IsToggled = editing.NecesitaNemancat;

        DeleteButton.IsVisible = true;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var den = DenumireEntry.Text?.Trim() ?? "";
        var tip = TipProbaEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(den))
        {
            await DisplayAlert("Eroare", "Denumirea este obligatorie.", "OK");
            return;
        }

        if (_editing == null)
        {
            await _service.AddAsync(new TipAnaliza
            {
                Denumire = den,
                TipProba = tip,
                NecesitaNemancat = NemancatSwitch.IsToggled
            });
        }
        else
        {
            _editing.Denumire = den;
            _editing.TipProba = tip;
            _editing.NecesitaNemancat = NemancatSwitch.IsToggled;

            await _service.UpdateAsync(_editing);
        }

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_editing == null) return;

        var ok = await DisplayAlert("Confirmare", "Sigur vrei să ștergi analiza?", "Da", "Nu");
        if (!ok) return;

        await _service.DeleteAsync(_editing.ID);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
