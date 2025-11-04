// DalList/DataSource.cs
namespace Dal;
using DO;

internal static class DataSource
{
    /// <summary>
    /// The in-memory list that stores Order records.
    /// </summary>
    internal static List<Order> Orders { get; } = new();

    /// <summary>
    /// Utility for tests: clears all in-memory data.
    /// Not part of any public interface; call from test code when needed.
    /// </summary>
    internal static void ClearAll() => Orders.Clear();
}
