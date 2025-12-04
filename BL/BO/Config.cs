using System;
using Helpers; 
namespace BO;

public class Config
{
    public double MaxRange { get; set; } // BL name, mapped to DAL.MaxCompanyDeliveryDistance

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

    public override string ToString() => this.ToStringProperty();
}
