using LaboratorAnalizeMobile.Models;
using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile;

public partial class RegisterPage : ContentPage
{
    private readonly IPacientService _pacienti;
    private readonly IUserAccountService _accounts;

    public RegisterPage(IPacientService pacienti, IUserAccountService accounts)
    {
        InitializeComponent();
        _pacienti = pacienti;
        _accounts = accounts;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var nume = NumeEntry.Text?.Trim();
        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(nume) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(pass))
        {
            ErrorLabel.Text = "Completează toate câmpurile.";
            ErrorLabel.IsVisible = true;
            return;
        }

        try
        {
            // 1) Creăm pacient
            var p = new Pacient { Nume = nume };
            await _pacienti.AddAsync(p); // setează p.ID

            // 2) Creăm cont legat de pacient
            await _accounts.CreateAsync(email, pass, p.ID);

            await DisplayAlert("Succes", "Cont creat! Te poți loga acum.", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
