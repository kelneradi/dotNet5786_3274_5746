using DalApi;
using DO;
using System;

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
        public class CourierInList
        {
            public int Id { get; set; }
            public string FullName { get; set; } = " ";
            public bool Active { get; set; }
            public ShippingType ShippingType { get; set; }
            public DateTime StartWork { get; set; }
            public int DailyDeliveredCount { get; set; }
            public int MonthlyDeliveredCount { get; set; }
            public int? CurrentOrderId { get; set; }
            public UserRole Role { get; set; }
        }
         public OrderInProgress? CurrentOrder { get; set; }
    }
}
