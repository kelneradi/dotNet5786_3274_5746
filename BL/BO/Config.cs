using System;
using Helpers; 

namespace BO
{
    public class Config
    {

        public int ManagerId { get; set; }

    public string ManagerPassword { get; set; } = string.Empty;

    public string CompanyAddress { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double AvgSpeedCar { get; set; }

    public double AvgSpeedMoto { get; set; }

    public double AvgSpeedBike { get; set; }
    public double AvgSpeedWalk { get; set; }
    public TimeSpan MaxDeliveryTime { get; set; }
    public TimeSpan RiskTime { get; set; }
    public TimeSpan InactiveTime { get; set; }
    public double MaxRange { get; set;}

        public override string ToString()
        {
            return
                $"""
         ManagerId: {ManagerId}
         ManagerPassword: {ManagerPassword}
         CompanyAddress: {CompanyAddress}
         Location: ({Latitude}, {Longitude})
         MaxRange: {MaxRange}
         AvgSpeedCar: {AvgSpeedCar}
         AvgSpeedMoto: {AvgSpeedMoto}
         AvgSpeedBike: {AvgSpeedBike}
         AvgSpeedWalk: {AvgSpeedWalk}
         MaxDeliveryTime: {MaxDeliveryTime}
         RiskTime: {RiskTime}
         InactiveTime: {InactiveTime}
         """;
        }
    }


     


    }


