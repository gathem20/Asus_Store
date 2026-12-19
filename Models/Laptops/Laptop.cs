using Asus.Models.EnumModel;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Asus.Models.Laptops
{
    public class Laptop
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Processor { get; set; }
        public string Ram { get; set; }
        public string Storage { get; set; }
        public string GraphicsCard { get; set; }
        public string Display { get; set; }
        public string OperatingSystem { get; set; }
        public string Battery { get; set; }
        public string Weight { get; set; }
        public string Resolution { get; set; }
        public string RefreshRate { get; set; }
        public string Color { get; set; }
        public string ChargerWattage { get; set; }
        public string Ports { get; set; }
        public string FaceId { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public int LaptopCategoryId { get; set; }
        public LaptopsCategory LaptopCategory { get; set; }

    }
}
