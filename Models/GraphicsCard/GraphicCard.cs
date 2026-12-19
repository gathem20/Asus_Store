using Asus.Models.Categories;
using Asus.Models.EnumModel;

namespace Asus.Models.GraphicsCard
{
    public class GraphicCard
    {
        public int Id { get; set; }
        public string ModelNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Chipset { get; set; }
        public string Memory { get; set; }
        
        public EnumIsStock.HaveStock Stock { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

    }
}
