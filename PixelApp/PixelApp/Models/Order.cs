using System;

namespace PixelApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderArticle { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int PickupPointId { get; set; }
        public string PickupAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
    }
}
