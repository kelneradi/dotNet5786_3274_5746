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

    public DateTime GetClock() => AdminManager.Now; // read-only

    public Config GetConfig() => AdminManager.GetConfig(); // read-only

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

    // STAGE 7 – Simulator control

    public void StartSimulator(int interval)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        AdminManager.Start(interval);             // STAGE 7
    }

    public void StopSimulator()
    {
        AdminManager.Stop();                      // STAGE 7
    }

}