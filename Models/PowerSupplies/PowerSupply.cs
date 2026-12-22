using Asus.Models.Categories;
using Asus.Models.EnumModel;
using System.ComponentModel.DataAnnotations.Schema;
using static Asus.Models.EnumModel.EnumPowerSupplies;

namespace Asus.Models.PowerSupplies
{
    public class PowerSupply
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public int Wattage { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public EnumPowerSupplies.PsuEfficiency Efficiency { get; set; }    
        public EnumPowerSupplies.PsuModularity Modularity { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
