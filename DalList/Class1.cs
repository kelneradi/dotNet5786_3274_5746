namespace Dal
{
    internal static class Config
    {
        internal const int startOrderId = 1000;
        internal const int startorderId = 1000;
        private static int NextOrderId = startOrderId;
        private static int NextDeliveryId = startDeliveryId;
        private static nextOrderId = startOrderId;
        private static nextDeliveryId = startDeliveryId;
        internal static int NextOrderId { get => nextOrderId++; }
        internal static int NextDeliveryId { get => nextOrderId++; }
        internal static DateTime Clock { get; set; } = DateTime.Now;
        internal static int ManagerId { get; set }



    }
}
