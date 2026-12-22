using Asus.Models.Cart;
using Asus.Models.Orders;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Asus.Models.Identity
{
    public class ApplicationUser: IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } 

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Cart.Cart? Cart { get; set; }
        public List<Orders.Order> Orders { get; set; }  
    }
}
