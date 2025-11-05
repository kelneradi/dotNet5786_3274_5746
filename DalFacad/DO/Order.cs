// DalFacade/DO/Order.cs
using System;

namespace DO;

/// </summary>
/// <param name="Id">
/// The Order identifier. May be 0 when created by client code; DAL assigns a new Id on insert.
/// </param>
/// <param name="Address">
/// The destination address (never stored as null; DAL normalizes null to empty string on insert/update).
/// </param>
public record Order
(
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
/// <summary>
/// Default connstructor for advanced stagas
/// <summary>

{
    public Order() : this(0, default, null, "", 0.0, 0.0, "", "", 0.0, 0.0, false, DateTime.Now) { }
};


/// <summary>
/// Default connstructor for advanced stagas
/// <summary>
 