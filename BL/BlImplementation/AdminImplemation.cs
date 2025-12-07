using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlApi;
using BO;
using Helpers;
namespace BlImplementation;

internal class AdminImplemation : IAdmin
{
    public void ForwardClock(DateTime clock)
    {
        AdminManager.UpdateClock(clock);
    }

    public DateTime GetClock()
    {
        return DateTime.Now;
    }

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
}

