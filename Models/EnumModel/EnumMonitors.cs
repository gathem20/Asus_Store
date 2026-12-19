using System.ComponentModel.DataAnnotations;

namespace Asus.Models.EnumModel
{
    public class EnumMonitors
    {

        public enum monitorType
        {
            LED,
            LCD,
            OLED,
            QLED,
            IPS,
            TN,
            VA,
            HDR,
           
        }
        public enum monitorResolution
        {
            [Display(Name = "1280 * 720")]
            HD,
            [Display ( Name = "1920 * 1080")]
            FullHD,
            [Display(Name = "2K")]
            QuadHD,
            UltraHD,
            [Display(Name = "4K")]
            FourK,
            [Display(Name = "8K")]
            EightK,
        }
        
    }
}
