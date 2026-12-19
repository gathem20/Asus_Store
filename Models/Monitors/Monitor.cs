using Asus.Models.Categories;
using Asus.Models.EnumModel;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Drawing;

namespace Asus.Models.Monitors
{
    public class Monitor
    {
        public int Id { get; set; }
        public string Name { get; set;  }
        public string Description { get; set;  }
       public decimal Price { get; set; }
        public string Size { get; set; }
        public string RefreshRate { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

       public EnumMonitors.monitorType monitorType { get; set; }
        public EnumMonitors.monitorResolution resolution { get; set; }
        public EnumIsStock.HaveStock Stock { get; set; }
    }
}
