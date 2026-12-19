using Asus.Models.Categories;

namespace Asus.Models.Desktops
{
    public class DesktopCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public List<DesktopPc> DesktopPcs { get; set; }
    }
}
