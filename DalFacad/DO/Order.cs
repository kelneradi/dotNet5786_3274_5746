using System;

namespace DO;

/// <summary>
/// Order entity describing a customer's request and delivery destination.
/// </summary>
/// <param name="Id">Running identifier allocated by the DAL once persisted.</param>
/// <param name="Type">Category of the order, derived from the business domain.</param>
/// <param name="Description">Optional free-text description supplied by the manager.</param>
/// <param name="Address">Full destination address of the customer.</param>
/// <param name="Latitude">Latitude coordinate of the destination address.</param>
/// <param name="Longitude">Longitude coordinate of the destination address.</param>
/// <param name="CustomerName">Full name of the customer who placed the order.</param>
/// <param name="CustomerPhone">Contact phone number of the customer.</param>
/// <param name="Volume">Package volume (cubic meters) or analogous measure.</param>
/// <param name="Weight">Package weight (kilograms) or analogous measure.</param>
/// <param name="IsFragile">Indicates whether the package must be handled carefully.</param>
/// <param name="CreatedAt">Timestamp when the order was opened.</param>
public record Order(
    int Id,
    OrderType Type,
    string? Description,
    string Address,
    double Latitude,
    double Longitude,
    string CustomerName,
    string CustomerPhone,
    double Volume,
    double Weight,
    bool IsFragile,
    DateTime CreatedAt
)
{
    /// <summary>
    /// Parameterless constructor required for later XML serialization stages.
    /// </summary>
    public Order()
        : this(0, OrderType.Drinks, null, string.Empty, 0d, 0d, string.Empty, string.Empty, 0d, 0d, false, DateTime.MinValue)
    {
    }
}