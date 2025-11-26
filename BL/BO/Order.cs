using System;
namespace BO
{
    public class Order
    {
        public int Id { get; set; }
        public OrderType Type { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        double Volume { get; set; }
        double Weight { get; set; }
        bool IsHot { get; set; }
        DateTime CreatedAt { get; set; }
    }
}
