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
        
        void ForwardClock(BO.TimeUnit unit);

        BO.Config GetConfig();
        void SetConfig(BO.Config config);

        #region Stage 5
        void AddConfigObserver(Action configObserver);
        void RemoveConfigObserver(Action configObserver);
        void AddClockObserver(Action clockObserver);
        void RemoveClockObserver(Action clockObserver);
        void StopSimulator();
        void StartSimulator(int interval);
        #endregion Stage 5



    }
}
