// DalList/ConfigImplementation.cs
using System;
using DalApi;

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

    public double? Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }

    public double? Longitude
    {
        get => Config.Longitude;
        set => Config.Longitude = value;
    }

    public double MaxCompanyDeliveryDistance
    {
        get => Config.MaxCompanyDeliveryDistance;
        set => Config.MaxCompanyDeliveryDistance = value;
    }

    public double AverageSpeedCar
    {
        get => Config.AvgSpeedCar;
        set => Config.AvgSpeedCar = value;
    }

    public double AverageSpeedMotorcycle
    {
        get => Config.AvgSpeedMoto;
        set => Config.AvgSpeedMoto = value;
    }

    public double AverageSpeedBike
    {
        get => Config.AvgSpeedBike;
        set => Config.AvgSpeedBike = value;
    }

    public double AveragSpeedFoot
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

    public void Reset() => Config.Reset();
}