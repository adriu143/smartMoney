namespace smartMoney
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Si existe token, abrir AppShell, si no, abrir LoginPage
            var token = Preferences.Get("jwt_token", null);
            if (!string.IsNullOrEmpty(token))
                MainPage = new AppShell();
            else
                MainPage = new NavigationPage(new Pages.LoginPage());

        }
    }
}
