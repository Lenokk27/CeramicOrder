using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class Client
    {
        public int ClientId { get; set; }
        [Required(ErrorMessage = "Укажите фамилию")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов")]
        public string? Surname { get; set; }

        [Required(ErrorMessage = "Укажите имя")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Укажите Отчество")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Отчество должно содержать от 2 до 50 символов")]

        public string? SecSurname { get; set; }

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string? PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string? Email { get; set; }
        public string? Address { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public virtual ICollection<Order>? Orders { get; set; }
    }
}
