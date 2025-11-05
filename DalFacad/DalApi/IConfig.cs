// DalFacade/DalApi/IConfig.cs
namespace DalApi;

/// <summary>
/// Minimal configuration surface for Stage 1.
/// Exposes the DAL "system clock" and a Reset method that
/// restores counters/clock to defaults (implemented inside Dal.Config).
/// No passwords or business parameters at this stage.
/// </summary>
public interface IConfig
{
    int NextOrderId { get; }

    int NextDeliveryId { get; }

    DateTime Clock { get; set; }

    int ManagerId { get; set; }

    internal static string? ManagerPassword { get; set; } = null;

    string? CompanyAddress { get; set; }

    double? Latitude { get; set; }

    double? Longitude { get; set; }

    double MaxCompanyDeliveryDistance { get; set; }

    double AvgSpeedCar { get; set; }

    double AvgSpeedMoto { get; set; }

    double AvgSpeedBike { get; set; }

    double AvgSpeedWalk { get; set; }

    TimeSpan MaxDeliveryTime { get; set; }

    TimeSpan RiskTime { get; set; }

    TimeSpan InactiveTime { get; set; }

    /// <summary>
    /// Resets configuration to defaults.
    /// Intended for tests/clean start between runs.
    /// </summary>
    void Reset();
}

