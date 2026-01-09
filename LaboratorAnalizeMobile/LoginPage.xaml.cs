using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile;

public partial class LoginPage : ContentPage
{
    private readonly IAuthService _auth;
    private readonly TipAnalizePage _tipAnalizePage;
    private readonly RegisterPage _registerPage;

    public LoginPage(IAuthService auth, TipAnalizePage tipAnalizePage, RegisterPage registerPage)
    {
        InitializeComponent();
        _auth = auth;
        _tipAnalizePage = tipAnalizePage;
        _registerPage = registerPage;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Completează email și parola!";
            ErrorLabel.IsVisible = true;
            return;
        }

        var ok = await _auth.LoginAsync(email, password);

        if (!ok)
        {
            ErrorLabel.Text = "Email sau parolă greșită!";
            ErrorLabel.IsVisible = true;
            return;
        }

        await Navigation.PushAsync(_tipAnalizePage);
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(_registerPage);
    }
}
