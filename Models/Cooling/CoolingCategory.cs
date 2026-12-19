using Asus.Models.Categories;

namespace Asus.Models.Cooling
{
    public class CoolingCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public List<AirCooling> AirCoolings { get; set; }
        public List<LiquidCooling> LiquidCoolings { get; set; }
    }
}
