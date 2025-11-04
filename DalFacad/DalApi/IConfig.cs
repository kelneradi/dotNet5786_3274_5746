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
    System.DateTime Clock { get; set; }

    /// <summary>
    /// Resets configuration to defaults.
    /// Intended for tests/clean start between runs.
    /// </summary>
    void Reset();
}
