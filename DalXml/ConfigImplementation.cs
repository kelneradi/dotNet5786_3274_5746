using DalApi;
using System;
// DalList/ConfigImplementation.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Clock;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Clock = value;
    }

    public int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerId;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerId = value;
    }

    public string ManagerPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerPassword;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerPassword = value ?? string.Empty;
    }

    public string? CompanyAddress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.CompanyAddress;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.CompanyAddress = value;
    }

    public double Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Latitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Latitude = value;
    }

    public double Longitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Longitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Longitude = value;
    }

    public double MaxCompanyDeliveryDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.MaxCompanyDeliveryDistance;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.MaxCompanyDeliveryDistance = value;
    }

    public double AvgSpeedCar
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedCar;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedCar = value;
    }

    public double AvgSpeedMoto
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedMoto;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedMoto = value;
    }

    public double AvgSpeedBike
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedBike;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedBike = value;
    }

    public double AvgSpeedWalk
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedWalk;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedWalk = value;
    }

    public TimeSpan MaxDeliveryTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.MaxDeliveryTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.MaxDeliveryTime = value;
    }

    public TimeSpan RiskTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.RiskTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.RiskTime = value;
    }

    public TimeSpan InactiveTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.InactiveTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.InactiveTime = value;
    }
    double? IConfig.Latitude
{
    get => Latitude;
    set => Latitude = value ?? throw new NullReferenceException("Latitude cannot be null");
}

double? IConfig.Longitude
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    get => Longitude;
    set => Longitude = value ?? throw new NullReferenceException("Longitude cannot be null");
}

    public void Reset() => Config.Reset();
}
