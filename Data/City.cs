using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class City
    {
        public int CityId { get; set; }

        [Required(ErrorMessage = "Укажите название города")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название города должно содержать от 2 до 100 символов")]
        public string? CityName { get; set; }

        // Навигационное свойство (опционально, но полезно)
        public virtual ICollection<ApplicationUser>? ApplicationUsers { get; set; }
    }
}
