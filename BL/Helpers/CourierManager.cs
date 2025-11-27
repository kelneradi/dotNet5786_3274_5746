using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

internal static class CourierManager
{
    private static IDal s_dal = Factory.Get;
    internal static BO.Courier ToBO(this DO.Courier courierDO)
    {
            return new BO.Courier()
            {
                Id = courierDO.Id,
                FullName = courierDO.FullName,
                Phone = courierDO.Phone,
                Mail = courierDO.Mail,
                Password = courierDO.Password,
                Active = courierDO.Active,
                ShippingType = (BO.ShippingType)courierDO.ShippingType,
                MaximumPersonalDistanceForDelivery = courierDO.MaximumPersonalDistanceForDelivery,
                StartWork = courierDO.StartWork

            };
    }

    internal static DO.Courier ToDO(this BO.Courier courierBO)
    {
        return new DO.Courier()
        {
            Id = courierBO.Id,
            FullName = courierBO.FullName,
            Phone = courierBO.Phone,
            Mail = courierBO.Mail,
            Password = courierBO.Password,
            Active = courierBO.Active,
            ShippingType = (DO.ShippingType)courierBO.ShippingType,
            MaximumPersonalDistanceForDelivery = courierBO.MaximumPersonalDistanceForDelivery,
            StartWork = courierBO.StartWork
        };
    }
    internal static IEnumerable<BO.Courier> GetAllCouriers()
    {
        try
        {
            
            return s_dal.Courier
                        .ReadAll()              
                        .Select(c => ToBO(c)); 
        }
        catch (Exception ex)
        {
          
            throw new BO.BoException("Failed to get all couriers from DAL.", ex);
        }
    }
    internal static IEnumerable<BO.Courier> GetActiveCouriers()
    {
        try
        {
            return s_dal.Courier
                        .ReadAll(c => c.Active)  
                        .Select(c => ToBO(c));   
        }
        catch (Exception ex)
        {
            throw new BO.BoException("Failed to get active couriers from DAL.", ex);
        }
    }
internal static class CourierEtaService
{
    private const double EarthRadiusKm = 6371.0;

    public static (double distanceKm, double? etaMinutes) CalculateEta(
        double courierLatDeg, double courierLonDeg,
        double targetLatDeg, double targetLonDeg,
        double speedKmh,
        double trafficMultiplier = 1.0)
    {
        ValidateCoordinates(courierLatDeg, courierLonDeg);
        ValidateCoordinates(targetLatDeg, targetLonDeg);

        if (trafficMultiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(trafficMultiplier), "trafficMultiplier must be > 0.");

        double lat1 = DegreesToRadians(courierLatDeg);
        double lon1 = DegreesToRadians(courierLonDeg);
        double lat2 = DegreesToRadians(targetLatDeg);
        double lon2 = DegreesToRadians(targetLonDeg);

        double distanceKm = HaversineDistanceKm(lat1, lon1, lat2, lon2);

        if (speedKmh <= 0)
            return (distanceKm, null);

        double etaMinutes = (distanceKm / speedKmh) * 60.0 * trafficMultiplier;

        return (distanceKm, etaMinutes);
    }

    private static void ValidateCoordinates(double lat, double lon)
    {
        if (lat < -90 || lat > 90)
            throw new ArgumentOutOfRangeException(nameof(lat), "Latitude must be between -90 and 90.");
        if (lon < -180 || lon > 180)
            throw new ArgumentOutOfRangeException(nameof(lon), "Longitude must be between -180 and 180.");
    }

    private static double DegreesToRadians(double deg) =>
        deg * Math.PI / 180.0;

    private static double HaversineDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        double dLat = lat2 - lat1;
        double dLon = lon2 - lon1;

        double a =
            Math.Pow(Math.Sin(dLat / 2), 2) +
            Math.Cos(lat1) * Math.Cos(lat2) *
            Math.Pow(Math.Sin(dLon / 2), 2);

        double c = 2 * Math.Asin(Math.Min(1.0, Math.Sqrt(a)));

        return EarthRadiusKm * c;
    }
}



}










