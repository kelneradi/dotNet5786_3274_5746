using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    public interface IAdmin
    {
        void ResetDB();
        void InitializeDB();
        DateTime GetClock();
        void ForwardClock(DateTime clock);
        BO.Config GetConfig();
        void SetConfig(BO.Config config);


    }
}
