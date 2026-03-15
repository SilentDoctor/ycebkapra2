using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ArendaApp.Services
{
    /// <summary>
    /// GET-запрос к TransferSimulator для получения номера телефона клиента.
    /// Сначала пробует localhost:4444, затем резервный prb.sylas.ru.
    /// </summary>
    public class TransferSimulatorService
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        private const string Local    = "http://localhost:4444/TransferSimulator/mobilePhone";
        private const string Fallback = "http://prb.sylas.ru/TransferSimulator/mobilePhone";

        public async Task<string> GetMobilePhoneAsync()
        {
            string? result = await TryFetchAsync(Local);
            if (result != null) return result;

            result = await TryFetchAsync(Fallback);
            if (result != null) return result;

            throw new Exception(
                "Эмулятор недоступен.\n" +
                "Убедитесь, что TransferSimulator.exe запущен (порт 4444),\n" +
                "или проверьте интернет-соединение для резервного адреса.");
        }

        private static async Task<string?> TryFetchAsync(string url)
        {
            try
            {
                var response = await Http.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                string json = await response.Content.ReadAsStringAsync();
                var dto = JsonConvert.DeserializeObject<PhoneDto>(json);
                return dto?.Value;
            }
            catch
            {
                return null;
            }
        }

        private class PhoneDto
        {
            [JsonProperty("value")]
            public string? Value { get; set; }
        }
    }
}
