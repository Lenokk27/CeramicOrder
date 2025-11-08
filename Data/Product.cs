using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Укажите название изделия")]
        [StringLength(100, MinimumLength = 3)]
        public string? Name { get; set; }
        [Range(0.01, 100000, ErrorMessage = "Цена должна быть положительной")]
        public decimal Price { get; set; }

        public int ProductCategoryId { get; set; }

        public string? ImageUrl { get; set; }

        public virtual ProductCategory? ProductCategory { get; set; }
        public virtual ICollection<OrderItem>? OrderItems { get; set; } 
    }
}
