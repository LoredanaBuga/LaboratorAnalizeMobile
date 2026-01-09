using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile;

public partial class App : Application
{
    private readonly LoginPage _loginPage;
    private readonly TipAnalizePage _tipAnalizePage;
    private readonly ProgramareReminderService _reminderService;
    private readonly LocalDb _db;

    public App(
        LoginPage loginPage,
        TipAnalizePage tipAnalizePage,
        ProgramareReminderService reminderService,
        LocalDb db)
    {
        InitializeComponent();
        _loginPage = loginPage;
        _tipAnalizePage = tipAnalizePage;
        _reminderService = reminderService;
        _db = db;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new NavigationPage(_loginPage));

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Inițializare DB
            await _db.InitAsync();

            // Încarcă sesiunea
            var auth = IPlatformApplication.Current!.Services.GetRequiredService<IAuthService>();
            await auth.LoadAsync();

            // Auto-login dacă există sesiune
            if (auth.Role == UserRole.Admin || auth.Role == UserRole.Pacient)
            {
                await _loginPage.Navigation.PushAsync(_tipAnalizePage);
            }


            // Verifică notificări
            await _reminderService.CheckTomorrowAppointmentsAsync();
        });

        return window;
    }
}
