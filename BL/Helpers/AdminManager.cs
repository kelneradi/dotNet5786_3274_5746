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
    /// Property for providing current application's clock value for any BL class that may need it
    /// </summary>
    public static DateTime Now { get => s_dal.Config.Clock; } //stage 4

    internal static event Action? ConfigUpdatedObservers; //stage 5 - for config update observers
    internal static event Action? ClockUpdatedObservers; //stage 5 - for clock update observers

    private static Task? _periodicTask = null; //stage 7

    /// <summary>
    /// Method to update application's clock from any BL class as may be required
    /// </summary>
    /// <param name="newClock">updated clock value</param>
    public static void UpdateClock(DateTime newClock) //stage 4-7
    {
        var oldClock = s_dal.Config.Clock; //stage 4
        s_dal.Config.Clock = newClock; //stage 4

        //Add calls here to any logic method that should be called periodically,
        //after each clock update
        //for example, Periodic students' updates:
        // - Go through all students to update properties that are affected by the clock update
        // - (students become not active after 5 years etc.)

        //Calling all the observers of clock update
        ClockUpdatedObservers?.Invoke(); //prepared for stage 5
    }

    /// <summary>
    /// Method for providing current configuration variables values for any BL class that may need it
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static BO.Config GetConfig() //stage 4
    => new BO.Config()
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


    /// <summary>
    /// Method for setting current configuration variables values for any BL class that may need it
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7
    public static void SetConfig(BO.Config configuration) //stage 4
    {
        bool configChanged = false; // stage 5

        if (s_dal.Config.MaxCompanyDeliveryDistance != configuration.MaxRange)
        {
            s_dal.Config.MaxCompanyDeliveryDistance = configuration.MaxRange;
            configChanged = true;
        }

        if (s_dal.Config.ManagerId != configuration.ManagerId)
        {
            s_dal.Config.ManagerId = configuration.ManagerId;
            configChanged = true;
        }

        if (s_dal.Config.ManagerPassword != configuration.ManagerPassword)
        {
            s_dal.Config.ManagerPassword = configuration.ManagerPassword;
            configChanged = true;
        }

        if (s_dal.Config.CompanyAddress != configuration.CompanyAddress)
        {
            s_dal.Config.CompanyAddress = configuration.CompanyAddress;
            configChanged = true;
        }

        if (s_dal.Config.Latitude != configuration.Latitude)
        {
            s_dal.Config.Latitude = configuration.Latitude;
            configChanged = true;
        }

        if (s_dal.Config.Longitude != configuration.Longitude)
        {
            s_dal.Config.Longitude = configuration.Longitude;
            configChanged = true;
        }

        if (s_dal.Config.AvgSpeedCar != configuration.AvgSpeedCar)
        {
            s_dal.Config.AvgSpeedCar = configuration.AvgSpeedCar;
            configChanged = true;
        }

        if (s_dal.Config.AvgSpeedMoto != configuration.AvgSpeedMoto)
        {
            s_dal.Config.AvgSpeedMoto = configuration.AvgSpeedMoto;
            configChanged = true;
        }

        if (s_dal.Config.AvgSpeedBike != configuration.AvgSpeedBike)
        {
            s_dal.Config.AvgSpeedBike = configuration.AvgSpeedBike;
            configChanged = true;
        }

        if (s_dal.Config.AvgSpeedWalk != configuration.AvgSpeedWalk)
        {
            s_dal.Config.AvgSpeedWalk = configuration.AvgSpeedWalk;
            configChanged = true;
        }

        if (s_dal.Config.MaxDeliveryTime != configuration.MaxDeliveryTime)
        {
            s_dal.Config.MaxDeliveryTime = configuration.MaxDeliveryTime;
            configChanged = true;
        }

        if (s_dal.Config.RiskTime != configuration.RiskTime)
        {
            s_dal.Config.RiskTime = configuration.RiskTime;
            configChanged = true;
        }

        if (s_dal.Config.InactiveTime != configuration.InactiveTime)
        {
            s_dal.Config.InactiveTime = configuration.InactiveTime;
            configChanged = true;
        }

        if (configChanged) // stage 5
            ConfigUpdatedObservers?.Invoke(); // stage 5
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
        lock (BlMutex) //stage 7
        {
            s_dal.ResetDB(); //stage 4
            AdminManager.UpdateClock(DateTime.Now);
            /* AdminManager.UpdateClock(AdminManager.Now); //stage 5 - needed since we want the label on Pl to be updated  */
            AdminManager.SetConfig(AdminManager.GetConfig()); //stage 5 - needed to update PL
        }
    }

    public static void InitializeDB() //stage 4-7
    {
        lock (BlMutex) //stage 7
        {
            DalTest.Initialization.Do(); //stage 4
            AdminManager.UpdateClock(DateTime.Now);

            /*    AdminManager.UpdateClock(AdminManager.Now);  //stage 5 - needed since we want the label on Pl to be updated  */
            AdminManager.SetConfig(AdminManager.GetConfig()); //stage 5 - needed for update the PL
        }
    }


    #endregion Stage 4-7

    #region Stage 7 base

    /// <summary>    
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running
    /// </summary>
    internal static readonly object BlMutex = new(); // BlMutex = s_dal; // This field is actually the same as s_dal - it is defined for readability of locks
    /// <summary>
    /// The thread of the simulator
    /// </summary>
    private static volatile Thread? s_thread;
    /// <summary>
    /// The Interval for clock updating
    /// in minutes by second (default value is 1, will be set on Start())    
    /// </summary>
    private static int s_interval = 1;
    /// <summary>
    /// The flag that signs whether simulator is running
    ///
    private static volatile bool s_stop = false;

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BLUnauthorizedException("Cannot perform the operation since Simulator is running");
    }

    [MethodImpl(MethodImplOptions.Synchronized)] //stage 7                                                 
    public static void Start(int interval)
    {
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            s_thread = new(clockRunner) { Name = "ClockRunner" };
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
            s_thread.Name = "ClockRunner stopped";
            s_thread = null;
        }
    }
    private static Task? _simulateTask = null;

    private static void clockRunner()
    {
        while (!s_stop)
        {
            UpdateClock(Now.AddMinutes(s_interval));

            //TO_DO: //stage 7
            //Add calls here to any logic simulation that was required in stage 7
            //for example: course registration simulation


            try
            {
                Thread.Sleep(1000); // 1 second
            }
            catch (ThreadInterruptedException) { }
        }
    }

    internal static bool IsAdmin(int requesterId)
    {
        return requesterId == s_dal.Config.ManagerId;
    }




    #endregion Stage 7 base
}

