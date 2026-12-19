using Asus.Models.EnumModel;

namespace Asus.Models.Accessories
{
    public class GamePads
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int Price { get; set; }
        public int GamePaQuantity { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public int AccessoriesId { get; set; }
        public AccessoriesCategory Accessories { get; set; }
        

    }
}
