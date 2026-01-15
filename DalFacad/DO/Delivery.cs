using System;

namespace DO;

/// <summary>
/// Delivery entity that links a courier to an order for a specific delivery attempt.
/// </summary>
/// <param name="Id">Unique running identifier of the delivery.</param>
/// <param name="OrderId">Identifier of the related order.</param>
/// <param name="CourierId">Identifier of the courier assigned to the delivery.</param>
/// <param name="ShippingType">Transportation method used during this delivery.</param>
/// <param name="StartDelivery">Timestamp when the courier started the delivery.</param>
/// <param name="CurrentDistance">Actual travel distance in kilometers, if already calculated.</param>
/// <param name="CompletionType">Outcome of the delivery attempt, if completed.</param>
/// <param name="EndDelivery">Timestamp when the delivery ended, if completed.</param>
public record Delivery(
    int Id,
    int OrderId,
    int CourierId,
    ShippingType ShippingType,
    DateTime StartDelivery,
    double? CurrentDistance,
    DeliveryCompletionType? CompletionType,
    DateTime? EndDelivery
)
{
    /// <summary>
    /// Parameterless constructor required for later XML serialization stages.
    /// </summary>
    public Delivery()
        : this(0, 0, 0, ShippingType.Car, DateTime.MinValue, null, null, null)
    {
    }

    public double Distance { get; set; }
}


