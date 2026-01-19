using BL.Helpers;
using BO;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;

namespace Helpers
{
    public static class CourierManager
    {
        // Observer manager for courier entities
        internal static ObserverManager Observers = new(); // stage 5
        //singleton DAL instance
        private static readonly IDal dal = Factory.Get;
        /// <summary>
        /// converts DO.Courier to BO.Courier
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        internal static BO.Courier ToBO(this DO.Courier c) => new BO.Courier
        {
            Id = c.Id,
            FullName = c.FullName,
            Phone = c.Phone,
            Mail = c.Mail,
            Password = c.Password,
            Active = c.Active,
            ShippingType = (BO.ShippingType)c.ShippingType,
            MaximumPersonalDistanceForDelivery = c.MaximumPersonalDistanceForDelivery,
            StartWork = c.StartWork,
            Role = (BO.UserRole)c.Role,
            Latitude = c.Latitude,
            Longitude = c.Longitude,
            Address = c.Address
        };
        /// <summary>
        /// converts BO.Courier to DO.Courier
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        internal static DO.Courier ToDO(this BO.Courier c) => new DO.Courier
        {
            Id = c.Id,
            FullName = c.FullName!,
            Phone = c.Phone!,
            Mail = c.Mail!,
            Password = c.Password!,
            Active = c.Active,
            ShippingType = (DO.ShippingType)c.ShippingType,
            MaximumPersonalDistanceForDelivery = c.MaximumPersonalDistanceForDelivery,
            StartWork = c.StartWork,
            Role = (DO.UserRole)c.Role,
            Latitude = c.Latitude,
            Longitude = c.Longitude,
            Address = c.Address
        };

        // ---------- ID validation helpers ----------

        public static bool IsIsraeliValidId(int id) =>
            IsIsraeliValidId(id.ToString());

        public static bool IsIsraeliValidId(string id)
        {

            string cleaned = new string(id.Where(char.IsDigit).ToArray());


            if (string.IsNullOrEmpty(cleaned) || cleaned.Length > 9) return false;


            cleaned = cleaned.PadLeft(9, '0');

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                int digit = cleaned[i] - '0';

                int factor = (i % 2 == 0) ? 1 : 2;
                int res = digit * factor;


                sum += res > 9 ? (res / 10) + (res % 10) : res;
            }

            return sum % 10 == 0;
        }
        internal static void ValidateCourierFormat(BO.Courier c)
        {
            if (!IsIsraeliValidId(c.Id))
                throw new BO.InvalidInputException("Courier id is not valid");

            if (!PhoneValid(c.Phone!))
                throw new BO.InvalidInputException("Invalid phone number");

            if (!IsValidEmail(c))
                throw new BO.InvalidInputException("Invalid email");
        }

        internal static void ValidateRequester(int requesterId, bool mustBeAdmin)
        {
            string idStr = requesterId.ToString();

            if (!IsIsraeliValidId(idStr))
                throw new BO.InvalidInputException("Invalid requester id");

            if (mustBeAdmin && !AdminManager.IsAdmin(requesterId))
                throw new BO.InvalidInputException("Requester has no permissions");
        }

        private static bool PhoneValid(string s) =>
            s != null && s.Length == 10 && s.StartsWith("0") && s.All(char.IsDigit);

        private static bool IsValidEmail(BO.Courier courier)
        {
            if (string.IsNullOrWhiteSpace(courier.Mail)) return false;
            string e = courier.Mail.Trim();
            int at = e.LastIndexOf('@');
            if (at < 0) return false;

            string local = e[..at];
            string domain = e[(at + 1)..];
            try
            {
                var idn = new IdnMapping();
                string asciiDomain = idn.GetAscii(domain);
                string normalized = $"{local}@{asciiDomain}";
                var addr = new MailAddress(normalized);
                return string.Equals(addr.Address, normalized, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        // ---------- Login / Get / List / CRUD ----------

        /*internal static BO.UserRole Login(int id, string password)
        {
            var courier = dal.Courier.Read(id)
                ?? throw new BO.InvalidInputException("User not found");

            if (courier.Password != password)
                throw new BO.InvalidInputException("Wrong password");

            return courier.IsAdmin ? BO.UserRole.Manager : BO.UserRole.Courier;
        }*/
        internal static BO.UserRole Login(int id, string password)
        {

            var config = dal.Config;
            if (id == config.ManagerId && password == config.ManagerPassword)
            {
                return BO.UserRole.Manager;
            }


            var courier = dal.Courier.Read(id);
            if (courier != null && courier.Password == password)
            {
                return BO.UserRole.Courier;
            }

            throw new BLNotFoundException("ID or Password incorrect");
        }

        internal static IEnumerable<BO.CourierInList> GetAllCouriers()
        {
            // 1. שליפת כל הנתונים הנדרשים מה-DAL פעם אחת (לשיפור ביצועים)
            var allDeliveries = dal.Delivery.ReadAll().ToList();
            var now = AdminManager.Now; // שימוש בזמן המערכת הנוכחי

            return dal.Courier.ReadAll().Select(c =>
            {
                // 2. סינון משלוחים שהסתיימו בהצלחה עבור השליח הספציפי
                var deliveredByCourier = allDeliveries.Where(d =>
                    d.CourierId == c.Id &&
                    d.EndDelivery != null &&
                    d.CompletionType == DO.DeliveryCompletionType.Provided);

                return new BO.CourierInList
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Active = c.Active,
                    ShippingType = (BO.ShippingType)c.ShippingType,
                    StartWork = c.StartWork,


                    CurrentOrderId = allDeliveries.FirstOrDefault(d => d.CourierId == c.Id && d.EndDelivery == null)?.OrderId,


                    DailyDeliveredCount = deliveredByCourier.Count(d => d.EndDelivery!.Value.Date == now.Date),


                    MonthlyDeliveredCount = deliveredByCourier.Count(d =>
                        d.EndDelivery!.Value.Month == now.Month &&
                        d.EndDelivery!.Value.Year == now.Year)
                };
            });
        }
        internal static BO.Courier GetCourier(int id)
        {
            DO.Courier? c;
            
            lock (AdminManager.BlMutex)
            {
                c = dal.Courier.Read(id);
            }

            if (c == null) throw new BO.BLNotFoundException("Courier doesn't exist");

            var courierBO = c.ToBO();

            
            DO.Delivery? activeDelivery;
            lock (AdminManager.BlMutex)
            {
                activeDelivery = dal.Delivery.ReadAll()
                    .FirstOrDefault(d => d.CourierId == id && d.EndDelivery == null);
            }

            var activeDelivery = dal.Delivery.ReadAll()
                .FirstOrDefault(d => d.CourierId == id && d.EndDelivery == null);

            if (activeDelivery != null)
            {
                DO.Order? orderDO;
                lock (AdminManager.BlMutex)
                {
                    orderDO = dal.Order.Read(activeDelivery.OrderId);
                }

                if (orderDO != null)
                {
                    courierBO.CurrentOrder = OrderManager.ToInProgressBO(activeDelivery, orderDO);
                }
            }

            return courierBO;
        }



        /* internal static void UpdateCourier(BO.Courier courier)
         {
             var old = dal.Courier.Read(courier.Id)
                 ?? throw new BO.BLNotFoundException("Courier doesn't exist");

             dal.Courier.Update(courier.ToDO());
             Observers.NotifyItemUpdated(courier.Id); //  stage 5
             Observers.NotifyListUpdated();           //  stage 5
         }*/
        internal static async Task UpdateCourierAsync(int requesterId, BO.Courier courier)
        {
            // prevent updates while simulator is running
            AdminManager.ThrowOnSimulatorIsRunning();

            // check requester authorization
            ValidateRequester(requesterId, mustBeAdmin: false);
            if (requesterId != courier.Id && !AdminManager.IsAdmin(requesterId))
                throw new BO.BLUnauthorizedException("You are not authorized to update this courier.");

            //format validation
            ValidateCourierFormat(courier);

            // compere with old data (inside a lock) 
            DO.Courier? oldCourierDO;
            lock (AdminManager.BlMutex)
            {
                oldCourierDO = dal.Courier.Read(courier.Id)
                    ?? throw new BO.BLNotFoundException($"Courier {courier.Id} not found.");
            }

            // change shipping type validation
            if (oldCourierDO.ShippingType != (DO.ShippingType)courier.ShippingType)
            {
                bool isBusy;
                lock (AdminManager.BlMutex)
                {
                    isBusy = dal.Delivery.ReadAll(d => d.CourierId == courier.Id && d.EndDelivery == null).Any();
                }
                if (isBusy)
                    throw new BO.BLInvalidOperationException("Cannot change shipping type while courier is on a delivery.");
            }

            // update coordinates if address changed or coordinates are null
            if (courier.Address != oldCourierDO.Address || courier.Latitude == null)
            {
                var location = await Helpers.Tools.GetLocationOfAddressAsync(courier.Address!);
                if (location != null)
                {
                    courier.Latitude = location.Value.lat;
                    courier.Longitude = location.Value.lon;
                }
            }

            // inside a lock, update the data store
            lock (AdminManager.BlMutex)
            {
                dal.Courier.Update(courier.ToDO());
            }

            // call observers
            Observers.NotifyItemUpdated(courier.Id);
            Observers.NotifyListUpdated();
        }
        /*internal static void AddCourier(BO.Courier courier)
        {
            if (dal.Courier.Read(courier.Id) != null)
                throw new BO.InvalidInputException("Courier already exists");

            dal.Courier.Create(courier.ToDO());
            Observers.NotifyListUpdated(); //  stage 5
        }*/




        //Async version of AddCourier to update coordinates before adding
        internal static async Task AddCourierAsync(BO.Courier courier)
        {
            //Check simulator status
            AdminManager.ThrowOnSimulatorIsRunning();

            // Check courier format
            ValidateCourierFormat(courier);

            //Here we use the await because it takes time to get the location
            var location = await Helpers.Tools.GetLocationOfAddressAsync(courier.Address!);
            if (location != null)
            {
                courier.Latitude = location.Value.lat;
                courier.Longitude = location.Value.lon;
            }

            //lock and store in the xml
            lock (AdminManager.BlMutex)
            {
                if (dal.Courier.Read(courier.Id) != null)
                    throw new BO.InvalidInputException("Courier already exists");

                dal.Courier.Create(courier.ToDO());
            }

            Observers.NotifyListUpdated();
        }
        
        internal static double CalculateSalary(int courierId)
        {
            lock (AdminManager.BlMutex)
            {
                var deliveries = dal.Delivery.ReadAll(d => d.CourierId == courierId &&
                                                          d.CompletionType == DO.DeliveryCompletionType.Provided);

                
                return 30 + deliveries.Sum(d => d.Distance * 5);
            }
        }

       

        internal static void DeleteCourier(int id)
        {
            var courier = dal.Courier.Read(id)
                ?? throw new BO.InvalidInputException("Courier does not exist");

            if (courier.Active)
                throw new BO.InvalidInputException("Cannot delete an active courier");

            dal.Courier.Delete(id);
            Observers.NotifyItemUpdated(id); //  stage 5
            Observers.NotifyListUpdated();   //  stage 5
        }

        internal static void DeactivateInactiveCouriers(DateTime oldClock, DateTime newClock)
        {
            if (newClock <= oldClock)
                return;

            List<int> deactivatedCouriers = new();

            lock (AdminManager.BlMutex)
            {
                var couriers = dal.Courier.ReadAll().Where(c => c.Active).ToList();
                var deliveries = dal.Delivery.ReadAll().ToList();

                foreach (var courier in couriers)
                {
                    
                    var lastDelivery = deliveries
                        .Where(d => d.CourierId == courier.Id && d.EndDelivery != null)
                        .OrderByDescending(d => d.EndDelivery)
                        .FirstOrDefault();

                    DateTime lastActivity =
                        lastDelivery?.EndDelivery
                        ?? courier.StartWork;

                    if (newClock >= lastActivity.AddMonths(6))
                    {
                        dal.Courier.Update(courier with { Active = false });
                        deactivatedCouriers.Add(courier.Id);
                    }
                }
            }

            foreach (var id in deactivatedCouriers)
                Observers.NotifyItemUpdated(id);

            if (deactivatedCouriers.Count > 0)
                Observers.NotifyListUpdated();
        }

    }
}