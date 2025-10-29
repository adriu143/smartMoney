using smartMoney.Services;
using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;

namespace smartMoney.Pages;

public partial class RegisterPage : ContentPage
{
    ApiService _api = new();
	public RegisterPage()
	{
		InitializeComponent();
	}
    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;
        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Error", "Por favor completa todos los campos.", "OK");
            return;
        }

        var ok = await _api.RegisterAsync(email, pass, nombre);
        if (ok)
        {
            await DisplayAlert("Éxito", "Cuenta creada correctamente. Ahora puedes iniciar sesión.", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Error", "No se pudo registrar. Intenta con otro correo.", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}