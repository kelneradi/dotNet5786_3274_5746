namespace BO
{
    public class Courier
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public string? Mail { get; set; }
        public string? Password { get; set; }
        public bool Active { get; set; }
        public ShippingType ShippingType { get; set; }
        public double? MaximumPersonalDistanceForDelivery { get; set; }
        public DateTime StartWork { get; set; }
        public UserRole Role { get; set; }
        public bool IsAdmin => Role == UserRole.Manager;
        public OrderInProgress? CurrentOrder { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
    }
}
