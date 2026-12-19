using Asus.Models.Categories;

namespace Asus.Models.Accessories
{
    public class AccessoriesCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }                
        public Category Category { get; set; }
        public List<GamePads> GamePads { get; set; }
        public List<Mouses> Mouses { get; set; }
        public List<MousePads> MousePads { get; set; }
        public List<HeadSets> HeadSets { get; set; }
        public List<GpuHolder> GpuHolders { get; set; }
        public List<Keyboards> Keyboards { get; set; }
    }
}
