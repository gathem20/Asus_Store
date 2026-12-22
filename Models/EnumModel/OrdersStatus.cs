namespace Asus.Models.EnumModel
{
    public class OrdersStatus
    {
        public enum OrderStatus
        {
            Pending,
            Processing,
            Shipped,
            Delivered,
            Cancelled
        }
    }
}
