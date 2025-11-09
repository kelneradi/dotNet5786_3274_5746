// DalList/ConfigImplementation.cs
namespace Dal;
using DalApi;
using Do;
using System;

public class ConfigImplementation : IConfig
{

    public int NextOrder => Config.NextOrderId;

    public int NextDeliveryId => Config.NextDeliveryId;  


    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    public int ManagerId
    {
        get => Config.ManagerID;
        set => Config.ManagerID = value;
    }

    public string ManagerPassword
    {
        get => Config.ManagerPassword;
        set => Config.ManagerPassword = value;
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


    public void Reset()
    {
        Config.Reset();
    }

}