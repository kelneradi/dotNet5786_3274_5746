using System;

namespace DO;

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
    bool IsHot,
    DateTime CreatedAt
)
{
    // Parameterless constructor for XML serialization
    public Order(): this(
        0,                  // Id
        default,            // Type
        null,               // Description
        string.Empty,       // Address (non-nullable)
        0.0,                // Latitude
        0.0,                // Longitude
        string.Empty,       // CustomerName (non-nullable)
        string.Empty,       // CustomerPhone (non-nullable)
        0.0,                // Volume
        0.0,                // Weight
        false,              // IsHot
        DateTime.MinValue)
    { }
}
