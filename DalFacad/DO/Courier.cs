using System;
using System.Data;

namespace DO;

/// <summary>
/// Courier entity encapsulating identification and operational details.
/// </summary>
/// <param name="Id">Unique national identifier of the courier.</param>
/// <param name="FullName">Courier full name (first and last).</param>
/// <param name="Phone">Personal phone number reachable during deliveries.</param>
/// <param name="Mail">Courier email address.</param>
/// <param name="Password">Authentication password (stage-dependent usage).</param>
/// <param name="Active">Indication whether the courier currently works with the company.</param>
/// <param name="ShippingType">Transportation method used for deliveries.</param>
/// <param name="MaximumPersonalDistanceForDelivery">Optional personal maximum aerial distance the courier accepts.</param>
/// <param name="StartWork">Date the courier started working for the company.</param>
public record Courier(
    int Id,
    string FullName,
    string Phone,
    string Mail,
    string Password,
    bool Active,
    ShippingType ShippingType,
    double? MaximumPersonalDistanceForDelivery,
    DateTime StartWork,
    UserRole Role,
    bool IsAdmin,
    double? Latitude,
    double? Longitude,
    string? Address
)
{
    /// <summary>
    /// Parameterless constructor required for later XML serialization stages.
    /// </summary>
    public Courier()
        : this(0, string.Empty, string.Empty, string.Empty, string.Empty, true, ShippingType.Car, null, DateTime.MinValue,UserRole.Courier, false,null,null,null)
    {
    }
}