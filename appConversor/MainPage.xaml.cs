namespace appConversor;

using appConversor.Services;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        var m = new List<string>
        {
             "Real", "Dólar", "Euro", "Libra", "Iene", "BTC"
    };
        pickerMoedaOrigem.ItemsSource = m; pickerMoedaDestino.ItemsSource = m;
    }

    private async void OnConverterClicked(object sender, EventArgs e)
    {
        try
        {
            if (!decimal.TryParse(txtValor.Text, out var amount))
            {
                lblResultado.Text = "Valor inválido";
                return;
            }

            var origem = pickerMoedaOrigem.SelectedItem?.ToString();
            var destino = pickerMoedaDestino.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(origem) || string.IsNullOrEmpty(destino))
            {
                lblResultado.Text = "Selecione as moedas";
                return;
            }

            string Map(string moeda) => moeda switch
            {
                "Real" => "BRL",
                "Dólar" => "USD",
                "Euro" => "EUR",
                "Libra" => "GBP",
                "Iene" => "JPY",
                _ => "USD"
            };

            var fromCode = Map(origem);
            var toCode = Map(destino);

            var service = new CurrencyService();
            var rates = await service.BuscarTaxasAsync();

            if (rates == null)
            {
                lblResultado.Text = "Erro ao carregar taxas";
                return;
            }

            if (fromCode != "USD" && !rates.ContainsKey(fromCode))
            {
                lblResultado.Text = $"Moeda {fromCode} não encontrada";
                return;
            }

            if (toCode != "USD" && !rates.ContainsKey(toCode))
            {
                lblResultado.Text = $"Moeda {toCode} não encontrada";
                return;
            }

            decimal rateFrom = fromCode == "USD"
                ? 1m
                : rates[fromCode];

            decimal rateTo = toCode == "USD"
                ? 1m
                : rates[toCode];

            decimal amountInUsd = fromCode == "USD"
                ? amount
                : amount / rateFrom;

            decimal converted = toCode == "USD"
                ? amountInUsd
                : amountInUsd * rateTo;

            lblResultado.Text =
                $"{amount:N2} {fromCode}\n=\n{converted:N2} {toCode}";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
