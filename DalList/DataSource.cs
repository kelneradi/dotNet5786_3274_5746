/// <summary>
/// The DataSource class provides static lists for all data entities in the project,
/// including Couriers, Orders, and Deliveries.
/// Each list is initialized as empty, and the items in the lists can be nullable.
/// </summary>
namespace Dal;
internal static class DataSource
{
    internal static List<DO.Courier> Couriers { get; } = new();
    internal static List<DO.Delivery> Deliveries { get; } = new();
    internal static List<DO.Order> Orders { get; } = new();
}


