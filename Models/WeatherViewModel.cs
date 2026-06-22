using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    // API'den dönen ana yanıt
    public class WeatherResponse
    {
        [JsonPropertyName("location")]
        public LocationInfo Location { get; set; }

        [JsonPropertyName("current")]
        public CurrentWeather Current { get; set; }
    }

    // Şehir ve Konum Bilgileri
    public class LocationInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }
    }

    // Anlık Hava Durumu Verileri
    public class CurrentWeather
    {
        [JsonPropertyName("temp_c")]
        public double TemperatureC { get; set; }

        [JsonPropertyName("condition")]
        public WeatherCondition Condition { get; set; }
    }

    // Hava Durumu İkonu ve Açıklaması
    public class WeatherCondition
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("icon")]
        public string Icon { get; set; }
    }
}