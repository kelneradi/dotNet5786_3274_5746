using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi;

    public interface ICourier
    {
        string EnteringTheSystem(int Name, int ID, int password );
        IEnumerable<BO.CourierInList> GetAllCouriers(int Id,bool? Active,Enum Information);
        BO.Courier GetCourierDetails(int ID, int CourierId);
        void UpdateCourierDetails(int ID, int CourierId);

        void DeleteCourier(int ID, int CourierId);
        void AddCourier(int ID, BO.Courier courier);


    }

