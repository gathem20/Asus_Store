using Asus.Models.Categories;
using Asus.Models.EnumModel;

namespace Asus.Models.Cases
{
    public class Case
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Size { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

    }
}
