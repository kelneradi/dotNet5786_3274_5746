using System;
namespace BO
{
    public class Order
    {
        public int Id { get; set; }
        public OrderType Type { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public double? Latitude { get; set; }
        public double Longitude { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public double Volume { get; set; }
        public double Weight { get; set; }
        public bool IsHot { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
