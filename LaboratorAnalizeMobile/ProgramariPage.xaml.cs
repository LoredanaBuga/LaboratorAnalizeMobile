using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class ProgramariPage : ContentPage
{
    private readonly IProgramareService _programareService;
    private readonly IPacientService _pacientService;
    private readonly IPachetAnalizeService _pachetService;
    private readonly IBuletinService _buletinService;
    private readonly ITipAnalizaService _tipService;
    private readonly IAuthService _auth;
    private readonly INotificationService _notification;

    public ProgramariPage(
        IProgramareService programareService,
        IPacientService pacientService,
        IPachetAnalizeService pachetService,
        IBuletinService buletinService,
        ITipAnalizaService tipService,
        IAuthService auth,
        INotificationService notification)
    {
        InitializeComponent();
        _programareService = programareService;
        _pacientService = pacientService;
        _pachetService = pachetService;
        _buletinService = buletinService;
        _tipService = tipService;
        _auth = auth;
        _notification = notification;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        var programari = await _programareService.GetAllAsync();
        var pacienti = await _pacientService.GetAllAsync();
        var pachete = await _pachetService.GetAllAsync();

        // 🔒 dacă e pacient → doar ale lui
        if (_auth.Role == UserRole.Pacient && _auth.PacientId.HasValue)
        {
            programari = programari
                .Where(p => p.PacientId == _auth.PacientId.Value)
                .ToList();
        }

        var rows = programari
            .OrderBy(p => p.DataOra)
            .Select(p =>
            {
                var pac = pacienti.FirstOrDefault(x => x.ID == p.PacientId);
                var pack = pachete.FirstOrDefault(x => x.ID == p.PachetId);

                return new RowVM
                {
                    Programare = p,
                    Titlu = $"{p.DataOra:dd.MM.yyyy HH:mm} - {(pac?.Nume ?? "Pacient?")}",
                    Subtitlu = $"{(pack?.Denumire ?? "Pachet?")}"
                };
            })
            .ToList();

        ProgramariCollection.ItemsSource = rows;

        AddBtn.IsVisible = true;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        // Pacientul își creează programare DOAR pentru el
        await Navigation.PushAsync(new ProgramareEditPage(
            _programareService, _pacientService, _pachetService, _auth));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (_auth.Role == UserRole.Pacient)
            return;

        if ((sender as Button)?.BindingContext is not RowVM row) return;

        await Navigation.PushAsync(new ProgramareEditPage(
            _programareService, _pacientService, _pachetService, row.Programare, _auth));
    }

    private async void OnRezultateClicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not RowVM row) return;

        await Navigation.PushAsync(new RezultatePage(
            _buletinService, _pacientService, _pachetService, _tipService, row.Programare, _auth, _notification));
    }

    private class RowVM
    {
        public Programare Programare { get; set; } = new();
        public string Titlu { get; set; } = "";
        public string Subtitlu { get; set; } = "";
    }
}
