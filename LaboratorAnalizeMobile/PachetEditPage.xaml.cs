using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class PachetEditPage : ContentPage
{
    private readonly IPachetAnalizeService _pachetService;
    private readonly ITipAnalizaService _tipService;
    private readonly PachetAnalize? _editing;

    private List<TipAnalizaVM> _tipuri = new();

    // ADD
    public PachetEditPage(IPachetAnalizeService pachetService, ITipAnalizaService tipService)
    {
        InitializeComponent();
        _pachetService = pachetService;
        _tipService = tipService;
        _editing = null;

        DeleteButton.IsVisible = false;
    }

    // EDIT
    public PachetEditPage(IPachetAnalizeService pachetService, ITipAnalizaService tipService, PachetAnalize editing)
        : this(pachetService, tipService)
    {
        _editing = editing;

        Title = "Editează pachet";
        DeleteButton.IsVisible = true;

        DenumireEntry.Text = editing.Denumire;
        PretEntry.Text = editing.Pret.ToString();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var allTipuri = await _tipService.GetAllAsync();

        _tipuri = allTipuri
            .Select(t => new TipAnalizaVM
            {
                ID = t.ID,
                Denumire = t.Denumire,
                IsSelected = _editing?.TipAnalizaIds?.Contains(t.ID) ?? false
            })
            .ToList();

        TipuriCollection.ItemsSource = _tipuri;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DenumireEntry.Text))
        {
            await DisplayAlert("Eroare", "Completează denumirea.", "OK");
            return;
        }

        if (!decimal.TryParse(PretEntry.Text, out var pret))
        {
            await DisplayAlert("Eroare", "Preț invalid.", "OK");
            return;
        }

        var selectedIds = _tipuri
            .Where(x => x.IsSelected)
            .Select(x => x.ID)
            .ToList();

        if (_editing == null)
        {
            await _pachetService.AddAsync(new PachetAnalize
            {
                Denumire = DenumireEntry.Text.Trim(),
                Pret = pret,
                TipAnalizaIds = selectedIds
            });
        }
        else
        {
            _editing.Denumire = DenumireEntry.Text.Trim();
            _editing.Pret = pret;
            _editing.TipAnalizaIds = selectedIds;

            await _pachetService.UpdateAsync(_editing);
        }

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_editing == null) return;

        var ok = await DisplayAlert("Confirmare", "Ștergi pachetul?", "Da", "Nu");
        if (!ok) return;

        await _pachetService.DeleteAsync(_editing.ID);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private class TipAnalizaVM
    {
        public int ID { get; set; }
        public string Denumire { get; set; } = "";
        public bool IsSelected { get; set; }
    }
}
