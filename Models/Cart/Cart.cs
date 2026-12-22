using Asus.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asus.Models.Cart
{
    public class Cart
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } 
        public ApplicationUser User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public List<CartItem> Items { get; set; } 

        [NotMapped]
        public decimal Total => Items?.Sum(i => i.UnitPrice * i.Quantity) ?? 0;

        [NotMapped]
        public int ItemsCount => Items?.Sum(i => i.Quantity) ?? 0;
    }
}
