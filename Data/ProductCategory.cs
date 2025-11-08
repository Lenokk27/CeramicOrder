using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class ProductCategory
    {
        public int ProductCategoryId { get; set; }
        [Required(ErrorMessage = "Укажите название категории")]
        [StringLength(50, MinimumLength = 2)]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<Product>? Products { get; set; } 
    }
}
