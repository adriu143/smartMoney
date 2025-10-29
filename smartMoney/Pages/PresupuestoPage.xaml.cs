using smartMoney.Services;
using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;

namespace smartMoney.Pages;

public partial class PresupuestoPage : ContentPage
{
    ApiService _api = new ApiService();
	public PresupuestoPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var presupuesto = await _api.GetCurrentPresupuestoAsync();
        if (presupuesto != null)
        {
            lblActual.Text = $"Presupuesto actual: {presupuesto.Monto:C2}";
            txtMonto.Text = presupuesto.Monto.ToString();
        }
        else
        {
            lblActual.Text = "No hay presupuesto definido.";
        }
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (!decimal.TryParse(txtMonto.Text, out decimal monto))
        {
            await DisplayAlert("Error", "Monto inválido", "OK");
            return;
        }

        var now = DateTime.Now;
        var presupuesto = new Presupuesto { Mes = now.Month, Año = now.Year, Monto = monto };
        var nuevoPresupuesto = await _api.SetPresupuestoAsync(presupuesto);
        if (nuevoPresupuesto != null)
        {
            await DisplayAlert("Éxito", "Presupuesto guardado", "OK");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo guardar", "OK");
        }

    }
}