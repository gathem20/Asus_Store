using Asus.Models.Accessories;
using Asus.Models.Cases;
using Asus.Models.Cooling;
using Asus.Models.Desktops;
using Asus.Models.GraphicsCard;
using Asus.Models.Laptops;
using Asus.Models.Monitors;
using Asus.Models.Motherboards;
using Asus.Models.PowerSupplies;

namespace Asus.Models.Categories
{
    public class Category
    {
       public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<AccessoriesCategory> AccessoriesCategories { get; set; }
        public List<LaptopsCategory> LaptopsCategories { get; set; }
        public List<DesktopCategory> DesktopCategories { get; set; }
        public List<Case> Cases { get; set; }
        public List<CoolingCategory> Cooling{ get; set; }
        public List<GraphicCard> GraphicsCard { get; set; }
        public List<Asus.Models.Monitors.Monitor> Monitors { get; set; }
        public List<Motherboard> Motherboards{ get; set; }
        public List<PowerSupply> PowerSupplies { get; set; }

    }
}
