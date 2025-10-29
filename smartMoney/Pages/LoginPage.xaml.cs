using smartMoney.Services;

namespace smartMoney.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api = new();
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Error", "Ingresa correo y contraseña", "OK");
            return;
        }
        var (ok, token, nombre) = await _api.LoginAsync(email, pass);
        if (!ok) { await DisplayAlert("Error", "Credenciales inválidas", "OK"); return; }
        Preferences.Set("jwt_token", token);
        Preferences.Set("user_name", nombre);
        Application.Current.MainPage = new AppShell();
    }

    private async void OnRegisterClicked(object sender, EventArgs e) { await Navigation.PushAsync(new RegisterPage()); }

    private async void OnDemoClicked(object sender, EventArgs e)
    {
        // credenciales demo
        EmailEntry.Text = "demo@smartmoney.com";
        PasswordEntry.Text = "demopass";
        await Task.Delay(200);
        OnLoginClicked(sender, e);
    }
}