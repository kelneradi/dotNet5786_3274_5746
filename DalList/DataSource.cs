using System.Collections.Generic;

namespace Dal;

/// <summary>
/// In-memory data storage for Stage 1, holding lists for each DO entity.
/// </summary>
internal static class DataSource
{
    internal static List<DO.Courier> Couriers { get; } = new();

    internal static List<DO.Order> Orders { get; } = new();

    internal static List<DO.Delivery> Deliveries { get; } = new();
}



