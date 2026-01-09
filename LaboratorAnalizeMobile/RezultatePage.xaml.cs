using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class RezultatePage : ContentPage
{
    private readonly IBuletinService _buletinService;
    private readonly IPacientService _pacientService;
    private readonly IPachetAnalizeService _pachetService;
    private readonly ITipAnalizaService _tipService;
    private readonly IAuthService _auth;
    private readonly INotificationService _notification;

    private readonly Programare _programare;

    private BuletinAnalize? _buletin;
    private List<TipAnaliza> _allTipuri = new();
    private List<RowVM> _rows = new();

    public RezultatePage(
        IBuletinService buletinService,
        IPacientService pacientService,
        IPachetAnalizeService pachetService,
        ITipAnalizaService tipService,
        Programare programare,
        IAuthService auth,
        INotificationService notification)
    {
        InitializeComponent();
        _buletinService = buletinService;
        _pacientService = pacientService;
        _pachetService = pachetService;
        _tipService = tipService;
        _programare = programare;
        _auth = auth;
        _notification = notification;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var pacienti = await _pacientService.GetAllAsync();
        var pachete = await _pachetService.GetAllAsync();
        _allTipuri = await _tipService.GetAllAsync();

        var pac = pacienti.FirstOrDefault(x => x.ID == _programare.PacientId);
        var pack = pachete.FirstOrDefault(x => x.ID == _programare.PachetId);

        InfoLabel.Text =
            $"Programare: {_programare.DataOra:dd.MM.yyyy HH:mm}\n" +
            $"Pacient: {(pac?.Nume ?? "Pacient?")}\n" +
            $"Pachet: {(pack?.Denumire ?? "Pachet?")}";

        _buletin = await _buletinService.GetOrCreateForProgramareAsync(_programare.ID);

        // dacă e prima dată: generează analizele din pachet
        if ((_buletin.Rezultate == null || _buletin.Rezultate.Count == 0) && pack != null)
        {
            var ids = pack.TipAnalizaIds ?? new List<int>();
            if (ids.Count > 0)
            {
                _buletin.Rezultate = ids
                    .Distinct()
                    .Select(id => new RezultatAnaliza { TipAnalizaId = id })
                    .ToList();

                await _buletinService.SaveAsync(_buletin); // salvăm imediat lista
            }
        }

        FinalizatSwitch.IsToggled = _buletin.EsteFinalizat;

        _rows = (_buletin.Rezultate ?? new List<RezultatAnaliza>())
            .Select(r =>
            {
                var tip = _allTipuri.FirstOrDefault(t => t.ID == r.TipAnalizaId);
                return new RowVM
                {
                    TipAnalizaId = r.TipAnalizaId,
                    DenumireTip = tip?.Denumire ?? $"Tip #{r.TipAnalizaId}",
                    Valoare = r.Valoare,
                    Unitate = r.Unitate,
                    IntervalRef = r.IntervalRef
                };
            })
            .OrderBy(x => x.DenumireTip)
            .ToList();

        RezultateCollection.ItemsSource = _rows;

        // 🔒 Rol PACIENT: read-only
        var isPacient = _auth.Role == UserRole.Pacient;

        SaveBtn.IsVisible = !isPacient;
        FinalizatSwitch.IsEnabled = !isPacient;

        // dezactivăm editarea din Entry-uri: cel mai simplu = dezactivezi tot CollectionView
        // (pentru afișare e ok; dacă vrei doar Entry read-only, îți fac și varianta aceea)
        RezultateCollection.IsEnabled = !isPacient;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_buletin == null) return;

        var wasFinalizat = _buletin.EsteFinalizat;
        var nowFinalizat = FinalizatSwitch.IsToggled;

        // validare simplă: dacă finalizezi, măcar o valoare completată
        if (nowFinalizat)
        {
            var hasAnyValue = _rows.Any(r => !string.IsNullOrWhiteSpace(r.Valoare));
            if (!hasAnyValue)
            {
                await DisplayAlert("Eroare", "Completează măcar o valoare înainte să finalizezi.", "OK");
                FinalizatSwitch.IsToggled = false;
                return;
            }
        }

        _buletin.EsteFinalizat = nowFinalizat;

        _buletin.Rezultate = _rows.Select(x => new RezultatAnaliza
        {
            TipAnalizaId = x.TipAnalizaId,
            Valoare = x.Valoare ?? "",
            Unitate = x.Unitate ?? "",
            IntervalRef = x.IntervalRef ?? ""
        }).ToList();

        await _buletinService.SaveAsync(_buletin);

        await DisplayAlert("OK", "Rezultate salvate.", "OK");

        // 🔔 notificare doar când trece din IN LUCRU -> FINALIZAT
        if (!wasFinalizat && nowFinalizat)
        {
            _notification.Show("Rezultate gata", "Buletinul a fost finalizat.");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private class RowVM
    {
        public int TipAnalizaId { get; set; }
        public string DenumireTip { get; set; } = "";

        public string? Valoare { get; set; }
        public string? Unitate { get; set; }
        public string? IntervalRef { get; set; }
    }
}
