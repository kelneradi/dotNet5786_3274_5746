using DalApi;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Dal;

internal static class Config
{
    // XML file names used by the DAL XML implementation
    internal const string s_data_config_xml = "data-config.xml";
    internal const string s_couriers_xml = "couriers.xml";
    internal const string s_deliveries_xml = "deliveries.xml";
    internal const string s_orders_xml = "orders.xml";

    // Returns a new unique ID for a courier and increments the counter in the XML
    internal static int NextCourierId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextCourierId");
        set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextCourierId", value);
    }

    // Returns a new unique ID for a delivery and increments the counter in the XML
    internal static int NextDeliveryId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value);
    }

    // Returns a new unique ID for an order and increments the counter in the XML
    internal static int NextOrderId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId");
        set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value);
    }

    // Stores and returns the system clock (used for simulation)
    internal static DateTime Clock
    {
        get => XMLTools.GetConfigDateVal(s_data_config_xml, "Clock");
        set => XMLTools.SetConfigDateVal(s_data_config_xml, "Clock", value);
    }

    // Stores and returns the manager's ID
    internal static int ManagerId
    {
        get => XMLTools.GetConfigIntVal(s_data_config_xml, "ManagerId");
        set => XMLTools.SetConfigIntVal(s_data_config_xml, "ManagerId", value);
    }

    // Stores and returns the manager's password
    internal static string ManagerPassword
    {
        get => XMLTools.GetConfigStringVal(s_data_config_xml, "ManagerPassword"); // Aditional Password
        set => XMLTools.SetConfigStringVal(s_data_config_xml, "ManagerPassword", value);
    }

    // Stores and returns the company's address
    internal static string CompanyAddress
    {
        get => XMLTools.GetConfigStringVal(s_data_config_xml, "CompanyAddress");
        set => XMLTools.SetConfigStringVal(s_data_config_xml, "CompanyAddress", value);
    }

    // Stores and returns the company's latitude (GPS)
    internal static double Latitude
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "Latitude");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "Latitude", value);
    }

    // Stores and returns the company's longitude (GPS)
    internal static double Longitude
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "Longitude");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "Longitude", value);
    }

    // Maximum distance (in whatever units you use) for company deliveries
    internal static double MaxCompanyDeliveryDistance
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "MaxCompanyDeliveryDistance");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "MaxCompanyDeliveryDistance", value);
    }

    // Average delivery speed when using a car
    internal static double AvgSpeedCar
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvgSpeedCar");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvgSpeedCar", value);
    }

    // Average delivery speed when using a motorcycle
    internal static double AvgSpeedMoto
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvgSpeedMoto");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvgSpeedMoto", value);
    }

    // Average delivery speed when using a bicycle
    internal static double AvgSpeedBike
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvgSpeedBike");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvgSpeedBike", value);
    }

    // Average delivery speed when walking
    internal static double AvgSpeedWalk
    {
        get => XMLTools.GetConfigDoubleVal(s_data_config_xml, "AvgSpeedWalk");
        set => XMLTools.SetConfigDoubleVal(s_data_config_xml, "AvgSpeedWalk", value);
    }

    // Maximum allowed time for completing a delivery
    internal static TimeSpan MaxDeliveryTime
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "MaxDeliveryTime");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "MaxDeliveryTime", value);
    }

    // Time threshold after which a delivery is considered at risk
    internal static TimeSpan RiskTime
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "RiskTime");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "RiskTime", value);
    }

    // Time after which a courier is considered inactive
    internal static TimeSpan InactiveTime
    {
        get => XMLTools.GetConfigTimeSpanVal(s_data_config_xml, "InactiveTime");
        set => XMLTools.SetConfigTimeSpanVal(s_data_config_xml, "InactiveTime", value);
    }

    // Resets all configuration values to default and writes them into the XML file
    internal static void Reset()
    {
        NextOrderId = 1000;
        NextCourierId = 1000;
        NextDeliveryId = 2000;
        Clock = DateTime.Now;
        ManagerId = 312548967;
        ManagerPassword = "Sarona123";
        CompanyAddress = "מתחם שרונה, תל אביב-יפו";
        Latitude = 32.0688;  
        Longitude = 34.7865;
        MaxCompanyDeliveryDistance = 50;
        AvgSpeedCar = 35.6;
        AvgSpeedMoto = 32;
        AvgSpeedBike = 32;
        AvgSpeedWalk = 4.0;
        MaxDeliveryTime = new TimeSpan(1, 0, 0);
        RiskTime = new TimeSpan(0, 45, 0);
        InactiveTime = new TimeSpan(1, 30, 0);
    }
}
