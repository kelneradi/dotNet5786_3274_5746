using BlApi;
using BO;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation
{
    internal class CourierImplamation : ICourier
    {
        public void AddCourier(string requesterId, Courier courier)
        {
            throw new NotImplementedException();
        }

        public void DeleteCourier(string requesterId, string courierId)
        {
            throw new NotImplementedException();
        }

        public Courier GetCourierDetails(string requesterId, string courierId)
        {
            
        }

        public IEnumerable<BO.CourierInList> GetCourierList(string requesterId, bool? isActiveFilter = null, CourierListSortBy? sortBy = null)
        {
            VlidateRequester(requesterId, mustBeAdmin: true);
            var list = CourierManager.GetAllCouriers();
            if(isActiveFilter!= null)
                list = list.Where(c => c.Active == isActiveFilter.Value);
            list = sortBy switch
            {
                CourierListSortBy.Id => list.OrderBy(c => c.Id),
                CourierListSortBy.Name => list.OrderBy(c => c.FullName),
                CourierListSortBy.ActiveStatus => list.OrderBy(c => c.Active),
                _ => list
            };

        }

        

        public UserRole Login(string id, string password)
        {
            if((string.IsNullOrEmpty(id)|| string.IsNullOrEmpty(password)))
                throw new BO.Exeception.InvalidInputException("ID and password cannot be empty");
            return CourierManager.Login(id, password);
        }

        public void UpdateCourier(string requesterId, Courier courier)
        {
            throw new NotImplementedException();
        }
    }
