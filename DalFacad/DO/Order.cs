using System;

namespace DO;

public record Order(
    int Id,
    OrderType? Type,
    string? Description,
    string? Address,
    double Latitude,
    double Longitude,
    string? CustomerName,
    string? CustomerPhone,
    double Volume,
    double Weight,
    bool IsHot,
    DateTime CreatedAt
)
{
    // Parameterless constructor for XML serialization
    public Order()
        : this(
            0,             
            null,          
            null,           
            null,   
            0.0,            
            0.0,            
            null,   
            null,   
            0.0,           
            0.0,            
            false,         
            DateTime.MinValue 
        )
    { }
}
