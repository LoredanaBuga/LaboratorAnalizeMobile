using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;
using System.Linq;

namespace LaboratorAnalizeMobile;

public partial class ProgramareEditPage : ContentPage
{
    private readonly IProgramareService _programareService;
    private readonly IPacientService _pacientService;
    private readonly IPachetAnalizeService _pachetService;
    private readonly IAuthService _auth;

    private Programare? _editing;

    private List<Pacient> _pacienti = new();
    private List<PachetAnalize> _pachete = new();

    // ADD
    public ProgramareEditPage(
        IProgramareService programareService,
        IPacientService pacientService,
        IPachetAnalizeService pachetService,
        IAuthService auth)
    {
        InitializeComponent();

        _programareService = programareService;
        _pacientService = pacientService;
        _pachetService = pachetService;
        _auth = auth;

        _editing = null;

        DeleteButton.IsVisible = false;

        DatePicker.Date = DateTime.Now.Date;
        TimePicker.Time = DateTime.Now.TimeOfDay;
    }

    // EDIT
    public ProgramareEditPage(
        IProgramareService programareService,
        IPacientService pacientService,
        IPachetAnalizeService pachetService,
        Programare editing,
        IAuthService auth)
        : this(programareService, pacientService, pachetService, auth)
    {
        _editing = editing;

        Title = "Editează programare";
        DeleteButton.IsVisible = true;

        DatePicker.Date = editing.DataOra.Date;
        TimePicker.Time = editing.DataOra.TimeOfDay;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _pacienti = await _pacientService.GetAllAsync();
        _pachete = await _pachetService.GetAllAsync();

        PacientPicker.ItemsSource = _pacienti;
        PacientPicker.ItemDisplayBinding = new Binding(nameof(Pacient.Nume));

        PachetPicker.ItemsSource = _pachete;
        PachetPicker.ItemDisplayBinding = new Binding(nameof(PachetAnalize.Denumire));

        // -------------------------
        // 🔒 Rol PACIENT: selectează automat pe el
        // -------------------------
        if (_auth.Role == UserRole.Pacient && _auth.PacientId.HasValue)
        {
            var me = _pacienti.FirstOrDefault(x => x.ID == _auth.PacientId.Value);
            PacientPicker.SelectedItem = me;

            // ascundem pickerul + label-ul pacientului (dacă ai label separat în XAML, îl ascunzi și pe el)
            PacientPicker.IsVisible = false;
        }
        else
        {
            PacientPicker.IsVisible = true;
        }

        // -------------------------
        // Selectare default pentru add/edit
        // -------------------------
        if (_editing == null)
        {
            if (_auth.Role != UserRole.Pacient)
                PacientPicker.SelectedIndex = _pacienti.Count > 0 ? 0 : -1;

            PachetPicker.SelectedIndex = _pachete.Count > 0 ? 0 : -1;
        }
        else
        {
            if (_auth.Role != UserRole.Pacient)
                PacientPicker.SelectedItem = _pacienti.FirstOrDefault(x => x.ID == _editing.PacientId);

            PachetPicker.SelectedItem = _pachete.FirstOrDefault(x => x.ID == _editing.PachetId);
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // pac = selectat din picker (admin) sau setat automat (pacient)
        if (PacientPicker.SelectedItem is not Pacient pac)
        {
            await DisplayAlert("Eroare", "Selectează un pacient.", "OK");
            return;
        }

        if (PachetPicker.SelectedItem is not PachetAnalize pachet)
        {
            await DisplayAlert("Eroare", "Selectează un pachet.", "OK");
            return;
        }

        var dataOra = DatePicker.Date + TimePicker.Time;

        if (dataOra < DateTime.Now.AddMinutes(-1))
        {
            await DisplayAlert("Eroare", "Nu poți salva o programare în trecut.", "OK");
            return;
        }

        if (_editing == null)
        {
            await _programareService.AddAsync(new Programare
            {
                DataOra = dataOra,
                PacientId = pac.ID,
                PachetId = pachet.ID
            });
        }
        else
        {
            // 🔒 dacă e pacient, nu permitem schimbarea pacientului (oricum e ascuns)
            _editing.DataOra = dataOra;
            _editing.PacientId = pac.ID;
            _editing.PachetId = pachet.ID;

            await _programareService.UpdateAsync(_editing);
        }

        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_editing == null) return;

        var ok = await DisplayAlert("Confirmare", "Sigur vrei să ștergi programarea?", "Da", "Nu");
        if (!ok) return;

        await _programareService.DeleteAsync(_editing.ID);
        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
