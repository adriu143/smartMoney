using Microcharts;
using SkiaSharp;
using smartMoney.Services;

namespace smartMoney.Pages;

public partial class DashboardPage : ContentPage
{
    private readonly ApiService _api = new();
	public DashboardPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var tx = await _api.GetTransactionsAsync();
        var saldo = tx.Sum(t => t.Monto);
        SaldoLabel.Text = saldo.ToString("C");

        var budget = await _api.GetCurrentPresupuestoAsync();
        if (budget != null)
        {
            BudgetLabel.Text = $"Presupuesto: {budget.Monto:C}";
            var spent = tx.Where(t => t.EsGasto && t.Fecha.Month == DateTime.UtcNow.Month).Sum(t => Math.Abs(t.Monto));
            var progress = budget.Monto <= 0 ? 0 : (double)(spent / budget.Monto);
            BudgetProgress.Progress = Math.Min(1, progress);
        }
        else
        {
            BudgetLabel.Text = "Presupuesto: sin configurar";
            BudgetProgress.Progress = 0;
        }

        CargarGraficas(tx);
    }

    private void CargarGraficas(List<Transaction> txs)
    {
        // Pie chart: gastos por categoría
        var categorias = txs
            .Where(t => t.EsGasto)
            .GroupBy(t => t.Categoria)
            .Select(g => new ChartEntry((float)g.Sum(t => Math.Abs(t.Monto)))
            {
                Label = g.Key,
                ValueLabel = g.Sum(t => Math.Abs(t.Monto)).ToString("C"),
                Color = SKColor.Parse(RandomColor())
            }).ToList();

        PieChartView.Chart = new DonutChart { Entries = categorias, HoleRadius = 0.5f };

        // Bar chart: últimos 5 movimientos
        var recientes = txs.OrderByDescending(t => t.Fecha).Take(5)
            .Select(t => new ChartEntry((float)t.Monto)
            {
                Label = t.Categoria,
                ValueLabel = t.Monto.ToString("C"),
                Color = t.EsGasto ? SKColor.Parse("#E53935") : SKColor.Parse("#43A047")
            }).ToList();

        BarChartView.Chart = new BarChart { Entries = recientes, LabelTextSize = 32 };
    }

    private string RandomColor()
    {
        var rand = new Random();
        return $"#{rand.Next(0x1000000):X6}";
    }

    private async void OnAddClicked(object s, EventArgs e) => await Navigation.PushAsync(new AddTransactionsPage());
    private async void OnViewTx(object s, EventArgs e) => await Navigation.PushAsync(new TransactionsPage());

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProfilePage());
    }
}