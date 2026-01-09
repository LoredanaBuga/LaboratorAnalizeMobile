using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class BuletinePage : ContentPage
{
    private readonly IProgramareService _programareService;
    private readonly IPacientService _pacientService;
    private readonly IPachetAnalizeService _pachetService;
    private readonly IBuletinService _buletinService;
    private readonly ITipAnalizaService _tipService;
    private readonly IAuthService _auth;
    private readonly INotificationService _notification;

    public BuletinePage(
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

        var programari = await _programareService.GetAllAsync();
        var pacienti = await _pacientService.GetAllAsync();
        var pachete = await _pachetService.GetAllAsync();
        var buletine = await _buletinService.GetAllAsync();

        // 🔒 dacă e pacient → doar ale lui
        if (_auth.Role == UserRole.Pacient && _auth.PacientId.HasValue)
        {
            programari = programari
                .Where(p => p.PacientId == _auth.PacientId.Value)
                .ToList();
        }

        var rows = programari
            .OrderByDescending(p => p.DataOra)
            .Select(p =>
            {
                var pac = pacienti.FirstOrDefault(x => x.ID == p.PacientId);
                var pack = pachete.FirstOrDefault(x => x.ID == p.PachetId);
                var b = buletine.FirstOrDefault(x => x.ProgramareId == p.ID);

                var status = b == null ? "Fără buletin" : (b.EsteFinalizat ? "GATA" : "În lucru");

                return new RowVM
                {
                    Programare = p,
                    Titlu = $"{p.DataOra:dd.MM.yyyy HH:mm} - {(pac?.Nume ?? "Pacient?")}",
                    Subtitlu = $"{(pack?.Denumire ?? "Pachet?")} • {status}"
                };
            })
            .ToList();

        BuletineCollection.ItemsSource = rows;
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
