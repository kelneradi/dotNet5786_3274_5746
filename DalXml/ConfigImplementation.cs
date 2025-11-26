using DalApi;
using System;
// DalList/ConfigImplementation.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal;

/// <summary>
/// Concrete DAL implementation that exposes configuration values via <see cref="IConfig"/>.
/// </summary>
internal class ConfigImplementation : IConfig
{
    public int NextOrderId => Config.NextOrderId;

    public int NextDeliveryId => Config.NextDeliveryId;

    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    public int ManagerId
    {
        get => Config.ManagerId;
        set => Config.ManagerId = value;
    }

    public string ManagerPassword
    {
        get => Config.ManagerPassword;
        set => Config.ManagerPassword = value ?? string.Empty;
    }

    public string? CompanyAddress
    {
        get => Config.CompanyAddress;
        set => Config.CompanyAddress = value;
    }

    public double Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }

    public double Longitude
    {
        get => Config.Longitude;
        set => Config.Longitude = value;
    }

    public double MaxCompanyDeliveryDistance
    {
        get => Config.MaxCompanyDeliveryDistance;
        set => Config.MaxCompanyDeliveryDistance = value;
    }

    public double AvgSpeedCar
    {
        get => Config.AvgSpeedCar;
        set => Config.AvgSpeedCar = value;
    }

    public double AvgSpeedMoto
    {
        get => Config.AvgSpeedMoto;
        set => Config.AvgSpeedMoto = value;
    }

    public double AvgSpeedBike
    {
        get => Config.AvgSpeedBike;
        set => Config.AvgSpeedBike = value;
    }

    public double AvgSpeedWalk
    {
        get => Config.AvgSpeedWalk;
        set => Config.AvgSpeedWalk = value;
    }

    public TimeSpan MaxDeliveryTime
    {
        get => Config.MaxDeliveryTime;
        set => Config.MaxDeliveryTime = value;
    }

    public TimeSpan RiskTime
    {
        get => Config.RiskTime;
        set => Config.RiskTime = value;
    }

    public TimeSpan InactiveTime
    {
        get => Config.InactiveTime;
        set => Config.InactiveTime = value;
    }
    double? IConfig.Latitude
{
    get => Latitude;
    set => Latitude = value ?? throw new NullReferenceException("Latitude cannot be null");
}

double? IConfig.Longitude
{
    get => Longitude;
    set => Longitude = value ?? throw new NullReferenceException("Longitude cannot be null");
}

    public void Reset() => Config.Reset();
}
