namespace DO;

public enum ShippingType
{
    Car,
    Bike,
    Foot,
    Bicycle,
}
public record Courier
 (
  int Id,
  string FullName,
  string Phone,
  string Password,
  string Mail,
  bool Active,
  ShippingType Type,
  double? DistanceDelivery = null,
  DateTime? StartWork = null
 );
