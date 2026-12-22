using Asus.Models.Categories;
using Asus.Models.EnumModel;
using System.ComponentModel.DataAnnotations.Schema;
using static Asus.Models.EnumModel.EnumMotherBoardFormFactor;

namespace Asus.Models.Motherboards
{
    public class Motherboard
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public string Socket { get; set; } 
        public string Chipset { get; set; }  
        public string MemoryType { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public EnumMotherBoardFormFactor.MotherboardFormFactor FormFactor { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }


    }
}
