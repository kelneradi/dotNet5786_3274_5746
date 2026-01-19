using BL.Helpers;
using BO;
using System.Runtime.CompilerServices;

namespace Helpers;

/// <summary>
/// Internal BL manager for all Application's Configuration Variables and Clock logic policies
/// </summary>
public static class AdminManager //stage 4
{
    #region Stage 4-7

    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4


    /// <summary>
    /// Provides the current system clock for BL
    /// </summary>
    public static DateTime Now => s_dal.Config.Clock; //stage 4

    internal static event Action? ConfigUpdatedObservers; //stage 5
    internal static event Action? ClockUpdatedObservers;  //stage 5

    /// <summary>
    /// Updates the system clock.
    /// Called by the simulator every second.
    /// </summary>
    public static void UpdateClock(DateTime newClock) //stage 4-7
    {
        var oldClock = s_dal.Config.Clock;
        s_dal.Config.Clock = newClock;

        // STAGE 7:
        // Call periodic updates asynchronously so the simulator thread is not blocked
        _ = Task.Run(() =>
         OrderManager.PeriodicOrdersUpdate(oldClock, newClock));

        if (IsSimulatorRunning)
        {
            _ = Task.Run(() =>
                CourierManager.DeactivateInactiveCouriers(oldClock, newClock));
        }

        ClockUpdatedObservers?.Invoke();
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static BO.Config GetConfig() => new BO.Config()
    {
        MaxRange = s_dal.Config.MaxCompanyDeliveryDistance,
        ManagerId = s_dal.Config.ManagerId,
        ManagerPassword = s_dal.Config.ManagerPassword,
        CompanyAddress = s_dal.Config.CompanyAddress ?? string.Empty,
        Latitude = s_dal.Config.Latitude ?? 0,
        Longitude = s_dal.Config.Longitude ?? 0,
        AvgSpeedCar = s_dal.Config.AvgSpeedCar,
        AvgSpeedMoto = s_dal.Config.AvgSpeedMoto,
        AvgSpeedBike = s_dal.Config.AvgSpeedBike,
        AvgSpeedWalk = s_dal.Config.AvgSpeedWalk,
        MaxDeliveryTime = s_dal.Config.MaxDeliveryTime,
        RiskTime = s_dal.Config.RiskTime,
        InactiveTime = s_dal.Config.InactiveTime
    };

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static void SetConfig(BO.Config configuration)
    {
        lock (BlMutex) // STAGE 7 – protect DAL access
        {
            s_dal.Config.MaxCompanyDeliveryDistance = configuration.MaxRange;
            s_dal.Config.ManagerId = configuration.ManagerId;
            s_dal.Config.ManagerPassword = configuration.ManagerPassword;
            s_dal.Config.CompanyAddress = configuration.CompanyAddress;
            s_dal.Config.Latitude = configuration.Latitude;
            s_dal.Config.Longitude = configuration.Longitude;
            s_dal.Config.AvgSpeedCar = configuration.AvgSpeedCar;
            s_dal.Config.AvgSpeedMoto = configuration.AvgSpeedMoto;
            s_dal.Config.AvgSpeedBike = configuration.AvgSpeedBike;
            s_dal.Config.AvgSpeedWalk = configuration.AvgSpeedWalk;
            s_dal.Config.MaxDeliveryTime = configuration.MaxDeliveryTime;
            s_dal.Config.RiskTime = configuration.RiskTime;
            s_dal.Config.InactiveTime = configuration.InactiveTime;
        }

        ConfigUpdatedObservers?.Invoke(); // notifications must be outside lock
    }

    public static void ForwardClock(BO.TimeUnit unit)
    {
        DateTime newTime = unit switch
        {
            BO.TimeUnit.Minute => Now.AddMinutes(1),
            BO.TimeUnit.Hour => Now.AddHours(1),
            BO.TimeUnit.Day => Now.AddDays(1),
            BO.TimeUnit.Month => Now.AddMonths(1),
            BO.TimeUnit.Year => Now.AddYears(1),
            _ => Now
        };

        UpdateClock(newTime);
    }

    public static void ResetDB() //stage 4-7
    {
        lock (BlMutex) // STAGE 7
        {
            s_dal.ResetDB();
            UpdateClock(DateTime.Now);
            SetConfig(GetConfig());
        }
    }

    public static void InitializeDB() //stage 4-7
    {
        lock (BlMutex) // STAGE 7
        {
            DalTest.Initialization.Do();
            UpdateClock(DateTime.Now);
            SetConfig(GetConfig());
        }
    }

    #endregion

    #region Stage 7 – Simulator

    /// <summary>
    /// Mutex used to protect BL-DAL critical sections
    /// </summary>
    internal static readonly object BlMutex = new();// STAGE 7

    /// <summary>
    /// Simulator thread
    /// </summary>
    private static volatile Thread? s_thread; // STAGE 7

    /// <summary>
    /// Minutes advanced per second
    /// </summary>
    private static int s_interval = 1; // STAGE 7

    /// <summary>
    /// Stop flag for simulator
    /// </summary>
    private static volatile bool s_stop = false; // STAGE 7

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BLTemporaryNotAvailableException(
                "Cannot perform the operation since Simulator is running");
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static void Start(int interval)
    {
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            s_thread = new Thread(clockRunner) { Name = "ClockRunner" };
            s_thread.Start();
        }
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static void Stop()
    {
        if (s_thread is not null)
        {
            s_stop = true;
            s_thread.Interrupt();
            s_thread = null;
        }
    }

    /// <summary>
    /// Main simulator loop
    /// </summary>
    private static async void clockRunner() 
    {
        while (!s_stop)
        {
            
            UpdateClock(Now.AddMinutes(s_interval));//the clock is runnig
            await OrderManager.SimulateOrdersAsync();

            try
            {
                await Task.Delay(1000); 
            }
            catch (Exception) { }
        }
    }
    internal static bool IsAdmin(int requesterId)
        => requesterId == s_dal.Config.ManagerId;
   
    public static bool IsSimulatorRunning => s_thread != null; 

    #endregion
}
