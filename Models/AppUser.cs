using Microsoft.AspNetCore.Identity;

namespace WeatherApp.Models
{
    // IdentityUser sınıfından miras alarak yerleşik özelliklerin gelmesini sağlıyoruz
    public class AppUser : IdentityUser
    {
        // Kullanıcının sistem açıldığında göreceği varsayılan şehir
        public string? FavoriteCity { get; set; }
    }
}