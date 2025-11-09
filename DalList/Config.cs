// DalList/Config.cs
namespace Dal;

/// <summary>
/// Global configuration for the DAL (Stage 1).
/// Holds running counters (IDs), a simulation clock, and a Reset method.
/// No business fields, no passwords — minimal spec for Stage 1.
/// </summary>
internal static class Config
{
    // --- Running counters (auto-increment IDs) ---
    internal const int startOrderId = 1000;
    internal const int startDeliveryId = 2000;

    // Internal counters that advance on every allocation
    private static int s_nextOrderId = startOrderId;
    private static int s_nextDeliveryId = startDeliveryId;

    /// <summary>
    /// Allocates a new Order ID (auto-increment).
    /// </summary>
    internal static int NextOrderId => s_nextOrderId++;

    /// <summary>
    /// Allocates a new Delivery ID (auto-increment).
    /// </summary>
    internal static int NextDeliveryId => s_nextDeliveryId++;

    // --- Simulation clock ---
    /// <summary>
    /// DAL "system clock" (used by later stages for time-related features).
    /// </summary>
    internal static DateTime Clock { get; set; } = DateTime.Now;
    internal static int ManagerID { get; set; }
    internal static string? ManagerPassword { get; set; }
    internal static string? CompanyAddress { get; set; }

    internal static double? Latitude { get; set; }
    internal static double? Longitude { get; set; }
    internal static double MaxCompanyDeliveryDistance { get; set; }
    internal static double AvgSpeedCar { get; set; }
    internal static double AvgSpeedBike { get; set; }
    internal static double AvgSpeedWalk { get; set; }

    internal static TimeSpan RiskTime { get; set; }
    internal static TimeSpan InactiveTime { get; set; }

    // --- Reset to defaults ---
    /// <summary>
    /// Resets counters back to their initial values and sets the clock to Now.
    /// Useful for tests and clean start between runs.
    /// </summary>
    internal static void Reset()
    {
        s_nextOrderId = startOrderId;
        s_nextDeliveryId = startDeliveryId;
        Clock = DateTime.Now;
    }
}
