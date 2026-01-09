using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class BuletinEditPage : ContentPage
{
    private readonly IBuletinService _buletinService;
    private readonly IProgramareService _programareService;
    private readonly IPachetAnalizeService _pachetService;
    private readonly ITipAnalizaService _tipService;

    private readonly Programare _programare;

    private BuletinAnalize? _buletin;
    private List<TipAnaliza> _allTipuri = new();
    private List<ResultRowVM> _rows = new();

    public BuletinEditPage(
        IBuletinService buletinService,
        IProgramareService programareService,
        IPachetAnalizeService pachetService,
        ITipAnalizaService tipService,
        Programare programare)
    {
        InitializeComponent();
        _buletinService = buletinService;
        _programareService = programareService;
        _pachetService = pachetService;
        _tipService = tipService;
        _programare = programare;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _allTipuri = await _tipService.GetAllAsync();
        _buletin = await _buletinService.GetOrCreateForProgramareAsync(_programare.ID);

        // ia pachetul din programare
        var pachet = await _pachetService.GetByIdAsync(_programare.PachetId);

        // dacă e prima dată și nu are rezultate -> generează automat din pachet
        if ((_buletin.Rezultate == null || _buletin.Rezultate.Count == 0) && pachet != null)
        {
            _buletin.Rezultate = pachet.TipAnalizaIds
                .Distinct()
                .Select(id => new RezultatAnaliza { TipAnalizaId = id })
                .ToList();
        }

        FinalizatSwitch.IsToggled = _buletin.EsteFinalizat;

        _rows = (_buletin.Rezultate ?? new List<RezultatAnaliza>())
            .Select(r =>
            {
                var tip = _allTipuri.FirstOrDefault(t => t.ID == r.TipAnalizaId);
                return new ResultRowVM
                {
                    TipAnalizaId = r.TipAnalizaId,
                    DenumireTip = tip?.Denumire ?? $"TipAnaliza #{r.TipAnalizaId}",
                    Valoare = r.Valoare,
                    Unitate = r.Unitate,
                    IntervalRef = r.IntervalRef
                };
            })
            .OrderBy(x => x.DenumireTip)
            .ToList();

        RezultateCollection.ItemsSource = _rows;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_buletin == null) return;

        _buletin.EsteFinalizat = FinalizatSwitch.IsToggled;

        _buletin.Rezultate = _rows
            .Select(x => new RezultatAnaliza
            {
                TipAnalizaId = x.TipAnalizaId,
                Valoare = x.Valoare ?? "",
                Unitate = x.Unitate ?? "",
                IntervalRef = x.IntervalRef ?? ""
            })
            .ToList();

        await _buletinService.SaveAsync(_buletin);

        await DisplayAlert("OK", _buletin.EsteFinalizat ? "Buletin salvat ca FINALIZAT." : "Buletin salvat.", "OK");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private class ResultRowVM
    {
        public int TipAnalizaId { get; set; }
        public string DenumireTip { get; set; } = "";

        public string? Valoare { get; set; }
        public string? Unitate { get; set; }
        public string? IntervalRef { get; set; }
    }
}
