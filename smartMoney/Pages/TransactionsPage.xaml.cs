using smartMoney.Services;
using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;

namespace smartMoney.Pages;

public partial class TransactionsPage : ContentPage
{
    ApiService _api = new();
	public TransactionsPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarTransacciones();
    }
    private async Task CargarTransacciones()
    {
        int userId = Preferences.Get("user_id", 0);
        var transacciones = await _api.GetTransactionsAsync();
        lstTransacciones.ItemsSource = transacciones;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddTransactionsPage());
    }
}