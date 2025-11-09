using System;

namespace Dal;

/// <summary>
/// Global configuration values and auto-increment counters for the DAL.
/// </summary>
internal static class Config
{
    /// <summary>Initial value for automatically allocated order identifiers.</summary>
    internal const int StartOrderId = 1000;

    /// <summary>Initial value for automatically allocated delivery identifiers.</summary>
    internal const int StartDeliveryId = 2000;

    private static int s_nextOrderId = StartOrderId;
    private static int s_nextDeliveryId = StartDeliveryId;

    /// <summary>Returns the next running order identifier.</summary>
    internal static int NextOrderId => s_nextOrderId++;

    /// <summary>Returns the next running delivery identifier.</summary>
    internal static int NextDeliveryId => s_nextDeliveryId++;

    /// <summary>Simulated system clock used across the application.</summary>
    internal static DateTime Clock { get; set; } = DateTime.Now;

    /// <summary>Unique identifier of the company manager.</summary>
    internal static int ManagerId { get; set; }

    /// <summary>Password used by the manager (optional in stage 1).</summary>
    internal static string ManagerPassword { get; set; } = string.Empty;

    /// <summary>Company headquarters full address.</summary>
    internal static string? CompanyAddress { get; set; }

    /// <summary>Latitude coordinate of the company address.</summary>
    internal static double? Latitude { get; set; }

    /// <summary>Longitude coordinate of the company address.</summary>
    internal static double? Longitude { get; set; }

    /// <summary>Maximum aerial distance (in km) the company accepts.</summary>
    internal static double MaxCompanyDeliveryDistance { get; set; }

    /// <summary>Average speed for car deliveries in km/h.</summary>
    internal static double AvgSpeedCar { get; set; }

    /// <summary>Average speed for motorcycle deliveries in km/h.</summary>
    internal static double AvgSpeedMoto { get; set; }

    /// <summary>Average speed for bicycle deliveries in km/h.</summary>
    internal static double AvgSpeedBike { get; set; }

    /// <summary>Average speed for walking deliveries in km/h.</summary>
    internal static double AvgSpeedWalk { get; set; }

    /// <summary>Maximum allowed delivery duration.</summary>
    internal static TimeSpan MaxDeliveryTime { get; set; }

    /// <summary>Time span after which an order is considered at risk.</summary>
    internal static TimeSpan RiskTime { get; set; }

    /// <summary>Time span of inactivity after which a courier becomes inactive.</summary>
    internal static TimeSpan InactiveTime { get; set; }

    /// <summary>
    /// Resets counters and configuration values to their initial defaults.
    /// </summary>
    internal static void Reset()
    {
        s_nextOrderId = StartOrderId;
        s_nextDeliveryId = StartDeliveryId;
        Clock = DateTime.Now;
        ManagerId = 0;
        ManagerPassword = string.Empty;
        CompanyAddress = null;
        Latitude = null;
        Longitude = null;
        MaxCompanyDeliveryDistance = 0;
        AvgSpeedCar = 0;
        AvgSpeedMoto = 0;
        AvgSpeedBike = 0;
        AvgSpeedWalk = 0;
        MaxDeliveryTime = TimeSpan.Zero;
        RiskTime = TimeSpan.Zero;
        InactiveTime = TimeSpan.Zero;
    }
}
