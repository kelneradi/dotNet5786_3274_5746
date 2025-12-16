using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlApi;
using BO;
using Helpers;
namespace BlImplementation;

internal class AdminImplementation : IAdmin
{
    public void ForwardClock(TimeSpan clock)
    {
        AdminManager.UpdateClock(AdminManager.Now.Add(clock));
    }


    public DateTime GetClock() => AdminManager.Now;

    public Config GetConfig()
    {
        return AdminManager.GetConfig();
    }

    public void InitializeDB()
    {
        AdminManager.InitializeDB();
    }

    public void ResetDB()
    {
        AdminManager.ResetDB();
    }

    public void SetConfig(Config config)
    {
        AdminManager.SetConfig(config);
    }
    #region Stage 5
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
   AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;
    #endregion Stage 5

}

