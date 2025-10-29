namespace smartMoney.Pages;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
        BindingContext = new
        {
            Nombre = Preferences.Get("user_name", "Usuario"),
            Correo = Preferences.Get("user_email", "correo@demo.com")
        };
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Remove("jwt_token");
        await Application.Current.MainPage.Navigation.PushAsync(new LoginPage());
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }
}