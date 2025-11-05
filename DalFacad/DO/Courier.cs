namespace DO;
public record Courier
 (
  int Id,
  string FullName,
  string Phone,
  string Password,
  string Mail,
  bool Active,
  ShippingType Type,
  double? MaximumPersonalDistanceForDelivery = null,
  DateTime? StartWork = null
 );
