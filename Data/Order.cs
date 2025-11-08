using System.ComponentModel.DataAnnotations;

namespace CeramicOrder.Data
{
    public class Order
    {
        public int OrderId { get; set; }

        public int ClientId { get; set; }

        public DateTime? OrderDate { get; set; }
        public string? DeliveryAddress { get; set; }

        public string? Notes { get; set; }

        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string? Status { get; set; } // значения: "New", "InProduction", "Ready", "Delivered"

        public virtual Client Client { get; set; } = null!;
        public virtual ICollection<OrderItem>? OrderItems { get; set; }
    }
}
