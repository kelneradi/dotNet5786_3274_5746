using Dal;

namespace DalXml
{
    internal static class Config
    {
        internal const string s_data_config_xml = "data-config.xml";
        internal const string s_couriers_xml = "couriers.xml";
        internal const string s_deliveries_xml = "deliveries.xml";
        internal const string s_orders_xml = "orders.xml";
        internal static int NextCourierId
        {
            get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextCourierId");
            private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextCourierId", value);
        }
        internal static int NextDeliveryId
        {
            get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId");
            private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value);
        }
        internal static int NextOrderId
        {
            get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId");
            private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value);
        }
        internal static DateTime Clock
        {
            get => XMLTools.GetConfigDateVal(s_data_config_xml, "Clock");
            set => XMLTools.SetConfigDateVal(s_data_config_xml, "Clock", value);
        }
        internal static void Reset()
        {
            NextCourierId = 1000;
            NextDeliveryId = 2000;
            NextOrderId = 3000;
            Clock = DateTime.Now;
            
        }




    }
}
