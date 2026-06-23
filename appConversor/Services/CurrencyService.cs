using System.Text.Json;

namespace appConversor.Services;

public class CurrencyService
{
    private const string Url =
        "https://openexchangerates.org/api/latest.json?app_id=f490efbcd52d48ee98fd62cf33c47b9e";

    public async Task<Dictionary<string, decimal>?> BuscarTaxasAsync()
    {
        try
        {
            using var client = new HttpClient();

            var resposta = await client.GetStringAsync(Url);

            var json = JsonDocument.Parse(resposta);

            var rates = json.RootElement.GetProperty("rates");

            Dictionary<string, decimal> resultado = new();

            foreach (var item in rates.EnumerateObject())
            {
                resultado[item.Name] = item.Value.GetDecimal();
            }

            return resultado;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro na API: {ex.Message}");
        }
    }
}