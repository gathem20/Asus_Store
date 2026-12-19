using Asus.Models.Categories;

namespace Asus.Models.Laptops
{
    public class LaptopsCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<Laptop> Laptops { get; set; }
        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}
