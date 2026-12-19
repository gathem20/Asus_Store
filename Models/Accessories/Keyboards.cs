using Asus.Models.EnumModel;

namespace Asus.Models.Accessories
{
    public class Keyboards
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public EnumAccessories.keyboardType SwitchType { get; set; }
        public string Size { get; set; }
        public string Description { get; set; }
        public EnumAccessories.connectionType ConnectionType { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
        public int AccessoriesId { get; set; }
        public AccessoriesCategory Accessories { get; set; }

    }
}
