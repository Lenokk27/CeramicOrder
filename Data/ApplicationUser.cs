using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Укажите фамилию")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов")]
        public string? Surname { get; set; }

        [Required(ErrorMessage = "Укажите имя")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Укажите отчество")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Отчество должно содержать от 2 до 50 символов")]
        public string? SecSurname { get; set; }

        [Required(ErrorMessage = "Выберите город")]
        public int? CityId { get; set; }

        // Навигационное свойство
        public virtual City? City { get; set; }

    }
}
