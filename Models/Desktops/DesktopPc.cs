using Asus.Models.EnumModel;

namespace Asus.Models.Desktops
{
    public class DesktopPc
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Processor { get; set; }
        public string GraphicsCard { get; set; }
        public string Ram { get; set; }
        public string Storage { get; set; }
        public string Cooling { get; set; }
        public string Motherboard { get; set; }
        public string PowerSupply { get; set; }
        public string OperatingSystem { get; set; }
        public string Size { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public int DesktopCategoryId { get; set; }
        public DesktopCategory DesktopCategory { get; set; }

    }
}
