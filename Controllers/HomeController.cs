using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly WeatherApiService _weatherService;

        public HomeController(WeatherApiService weatherService)
        {
            _weatherService = weatherService;
        }

        // Kullanýcý sayfaya ilk girdiðinde veya arama yaptýðýnda çalýþýr
        public async Task<IActionResult> Index(string query)
        {
            WeatherResponse weatherData = null;

            // Eðer kullanýcý bir arama yaptýysa servise istek at
            if (!string.IsNullOrEmpty(query))
            {
                weatherData = await _weatherService.GetWeatherAsync(query);

                // Eðer arama yapýldý ama veri null geldiyse, þehir bulunamamýþtýr
                if (weatherData == null)
                {
                    ViewBag.ErrorMessage = "Girdiðiniz þehir bulunamadý veya bir hata oluþtu. Lütfen tekrar deneyin.";
                }
            }

            // Veriyi View'a gönder
            return View(weatherData);
        }
    }
}