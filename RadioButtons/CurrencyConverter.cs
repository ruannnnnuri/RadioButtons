using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace RadioButtons
{
    public class CurrencyConverter
    {
        private readonly HttpClient _httpClient;

        public CurrencyRates ratesUSD;
        public string USDtoEUR;
        public string USDtoBRL;
        public string USDtoARS;


        public CurrencyRates ratesBRL;
        public string BRLtoUSD;
        public string BRLtoEUR;
        public string BRLtoARS;


        public CurrencyRates ratesEUR;
        public string EURtoBRL;
        public string EURtoUSD;
        public string EURtoARS;

        public CurrencyRates ratesARS;
        public string ARStoBRL;
        public string ARStoUSD;
        public string ARStoEUR;


        public CurrencyConverter()
        {
            _httpClient = new HttpClient();

            GetAllCurrencyRates();
        }

        public async Task<CurrencyRates> GetRatesAsync(string baseCurrency)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                return loadFromFile(baseCurrency);
            }
            else
            {
                try
                {
                    var url = $"https://open.er-api.com/v6/latest/{baseCurrency}";

                    HttpResponseMessage response = await _httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    var jsonString = await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<CurrencyRates>(jsonString);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Falha ao tentar desserializar!");
                }
            }
        }

        private async void GetAllCurrencyRates()
        {
            ratesUSD = await GetRatesAsync("USD");
            ratesBRL = await GetRatesAsync("BRL");
            ratesEUR = await GetRatesAsync("EUR");
            ratesARS = await GetRatesAsync("ARS");

            saveToFile(ratesUSD, "USD");
            saveToFile(ratesBRL, "BRL");
            saveToFile(ratesEUR, "EUR");
            saveToFile(ratesARS, "ARS");
        }

        public decimal ConvertValue(decimal amount, string from, string to)
        {
            // 1. Modificar a função para que os Pickers aceitem mais do
            // que 3 tipos de moeda. 

            if (from == "USD")
                return amount * ratesUSD.rates[to];
            else if (from == "BRL")
                return amount * ratesBRL.rates[to];
            else if (from == "EUR")
                return amount * ratesEUR.rates[to];
            else if (from == "ARS")
                return amount * ratesARS.rates[to];
            else
                return amount;
        }
        // 2. Criar uma classe para salvar e para ler
        // todos os dados das cotações em  
        // arquivos no dispositivo no formato da string JSON
        // São 3 arquivos. Um para cada moeda.
        // Permite que o aplicativo funcione tanto Online quanto Offline

        private void saveToFile(CurrencyRates rates, string currency)
        {
            // Salvar o JSON em um arquivo
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), $"last_currency_rates_{currency}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(rates));
        }

        public CurrencyRates loadFromFile(string currency)
        {
            // Ler o JSON de um arquivo
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), $"last_currency_rates_{currency}.json");
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<CurrencyRates>(jsonString);
            }
            else
            {
                throw new Exception("Arquivo de cotações não encontrado.");
            }
        }
    }
}
