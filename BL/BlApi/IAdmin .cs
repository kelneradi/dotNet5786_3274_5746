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
        #endregion Stage 5

        // STAGE 7 – Simulator control
        void StartSimulator(int interval);
        void StopSimulator();


    }
}
