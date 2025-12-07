namespace BO
{
    public class CourierInList
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public bool Active { get; set; }
        public ShippingType ShippingType { get; set; }
        public DateTime StartWork { get; set; }
        public int DailyDeliveredCount { get; set; }
        public int MonthlyDeliveredCount { get; set; }
        public int? CurrentOrderId { get; set; }
    }
}
