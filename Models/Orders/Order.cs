using Asus.Models.EnumModel;
using Asus.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Asus.Models.EnumModel.OrdersStatus;
using static Asus.Models.EnumModel.PaymentMethods;
using static Asus.Models.EnumModel.PaymentsStatus;

namespace Asus.Models.Orders
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string OrderNumber { get; set; }

        [Required]
        public string UserId { get; set; } 
        public ApplicationUser User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal SubTotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }

        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } 

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } 

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public PaymentMethod PaymentMethod { get; set; } 
        public PaymentStatus PaymentStatus { get; set; } 

        [MaxLength(100)]
        public string? TrackingNumber { get; set; }

        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        [MaxLength(500)]
        public string? CancellationReason { get; set; }

        public List<OrderItem> Items { get; set; } = new();

        [NotMapped]
        public int ItemsCount => Items?.Sum(i => i.Quantity) ?? 0;
    }
}
