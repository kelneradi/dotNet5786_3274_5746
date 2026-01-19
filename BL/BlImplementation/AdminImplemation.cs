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
    public void ForwardClock(BO.TimeUnit unit)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        AdminManager.ForwardClock(unit);
    }

    public DateTime GetClock() => AdminManager.Now;

    public Config GetConfig() => AdminManager.GetConfig();

    public void InitializeDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        AdminManager.InitializeDB();
    }

    public void ResetDB()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        AdminManager.ResetDB();
    }

    public void SetConfig(Config config)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        AdminManager.SetConfig(config);
    }

    
    public bool IsSimulatorRunning() => AdminManager.IsSimulatorRunning;

    #region Stage 5 - Observers
    public void AddClockObserver(Action clockObserver) =>
        AdminManager.ClockUpdatedObservers += clockObserver;

    public void RemoveClockObserver(Action clockObserver) =>
        AdminManager.ClockUpdatedObservers -= clockObserver;

    public void AddConfigObserver(Action configObserver) =>
        AdminManager.ConfigUpdatedObservers += configObserver;

    public void RemoveConfigObserver(Action configObserver) =>
        AdminManager.ConfigUpdatedObservers -= configObserver;
    #endregion

    #region Stage 7 – Simulator control
    public void StartSimulator(int interval)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        AdminManager.Start(interval);
    }

    public void StopSimulator()
    {
        AdminManager.Stop();
    }
    #endregion
}