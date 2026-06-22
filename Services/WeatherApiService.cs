using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration; // IConfiguration için gerekli
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        // IConfiguration sayesinde appsettings.json dosyasındaki verilere erişiyoruz
        public WeatherApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            // appsettings.json içerisindeki hiyerarşiyi ":" ile takip ederek değeri okuyoruz
            _apiKey = configuration["WeatherApiSettings:ApiKey"];
        }

        public async Task<WeatherResponse> GetWeatherAsync(string query)
        {
            try
            {
                string url = $"http://api.weatherapi.com/v1/current.json?key={_apiKey}&q={query}&lang=tr";

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<WeatherResponse>(jsonString);
                    return result;
                }

                // 400 veya farklı bir hata kodu dönerse null döndür
                return null;
            }

            catch (Exception)
            {
                return null;
            }
        }
    }
}