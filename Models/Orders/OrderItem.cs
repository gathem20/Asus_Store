using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Asus.Models.EnumModel.ProductsTypes;

namespace Asus.Models.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public ProductType ProductType { get; set; }
        public int ProductId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } 

        [MaxLength(500)]
        public string? ProductImage { get; set; }

        public decimal UnitPrice { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [NotMapped]
        public decimal SubTotal => UnitPrice * Quantity;
    }
}
