using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        [Required(ErrorMessage = "Заказ обязателен")]
        public int? OrderId { get; set; }

        [Required(ErrorMessage = "Изделие обязательно")]
        public int? ProductId { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Цена за единицу обязательна")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0")]
        public decimal UnitPrice { get; set; }

        [Required(ErrorMessage = "Общая цена обязательна")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Общая цена должна быть больше 0")]
        public decimal TotalPrice { get; set; }

        public virtual Order? Order { get; set; }
        public virtual Product? Product { get; set; }
    }
}
