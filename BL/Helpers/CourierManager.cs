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
            var c = dal.Courier.Read(id)
                ?? throw new BO.BLNotFoundException("Courier doesn't exist");

            var courierBO = c.ToBO();

           
            var activeDelivery = dal.Delivery.ReadAll()
                .FirstOrDefault(d => d.CourierId == id && d.EndDelivery == null);

            if (activeDelivery != null)
            {
                var orderDO = dal.Order.Read(activeDelivery.OrderId);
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

        public static async Task SimulateCouriersActivityAsync()
        {
            // STAGE 7 – prevent overlapping simulation runs
            if (s_simulationMutex.CheckAndSetInProgress())
                return;

            try
            {
                var now = AdminManager.Now;            // STAGE 7 – use system clock
                var cfg = AdminManager.GetConfig();    // STAGE 7

                // ---------- Step 1: read concrete lists (ToList) under lock ----------
                List<DO.Courier> couriers;
                List<DO.Order> orders;
                List<DO.Delivery> deliveries;

                lock (AdminManager.BlMutex) // STAGE 7 – DAL access protected
                {
                    couriers = dal.Courier.ReadAll().Where(c => c.Active).ToList(); // ToList immediately
                    orders = dal.Order.ReadAll().ToList();                          // ToList immediately
                    deliveries = dal.Delivery.ReadAll().ToList();                   // ToList immediately
                }

                // For notifications (outside lock)
                var changedCourierIds = new HashSet<int>();
                var changedOrderIds = new HashSet<int>();
                bool listChanged = false;

                // Quick lookup: active delivery per courier (if exists)
                var activeDeliveryByCourier =
                    deliveries.Where(d => d.EndDelivery == null)
                              .GroupBy(d => d.CourierId)
                              .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.StartDelivery).First());

                // Quick lookup: orders that currently have an active delivery
                var orderHasActiveDelivery =
                    deliveries.Where(d => d.EndDelivery == null)
                              .Select(d => d.OrderId)
                              .ToHashSet();

                foreach (var courier in couriers)
                {
                    bool hasActive = activeDeliveryByCourier.TryGetValue(courier.Id, out var activeDel);

                    // -----------------------------
                    // 1) Courier has NO active delivery
                    // -----------------------------
                    if (!hasActive)
                    {
                        // 0.15 chance courier is "free" right now
                        if (s_rand.NextDouble() > 0.15)
                            continue;

                        // 50% chance he actually chooses an order after opening the screen
                        if (s_rand.NextDouble() > 0.50)
                            continue;

                        // Choose an order according to existing logic constraints (distance, etc.)
                        // We simulate "open orders screen" WITHOUT network calls:
                        // - only orders with status Open (no deliveries / last not active)
                        // - within courier's personal/company max range
                        var candidates = new List<DO.Order>();

                        double courierMax = courier.MaximumPersonalDistanceForDelivery.HasValue
                            ? (double)courier.MaximumPersonalDistanceForDelivery.Value
                            : (double)cfg.MaxRange;

                        double maxDistance = Math.Min(courierMax, (double)cfg.MaxRange);

                        foreach (var o in orders)
                        {
                           
                            {
                                if (orderHasActiveDelivery.Contains(o.Id))
                                    continue;

                                if (deliveries.Any(d => d.OrderId == o.Id && d.EndDelivery != null))
                                    continue;

                                double Distance = AirDistanceKm(cfg.Latitude, cfg.Longitude, o.Latitude, o.Longitude);
                                if (Distance <= maxDistance)
                                    candidates.Add(o);
                            }

                            // must be "Open": no deliveries at all OR last ended (i.e., no active)
                            // (We already ensured no active delivery above, so we accept it as open candidate)
                            double air = AirDistanceKm(cfg.Latitude, cfg.Longitude, o.Latitude, o.Longitude);
                            if (air <= maxDistance)
                                candidates.Add(o);
                        }

                        if (candidates.Count == 0)
                            continue;

                        var chosen = candidates[s_rand.Next(candidates.Count)];

                        // Create new delivery (DAL call under lock, as tight as possible)
                        lock (AdminManager.BlMutex)
                        {
                            dal.Delivery.Create(new DO.Delivery
                            {
                                CourierId = courier.Id,
                                OrderId = chosen.Id,
                                StartDelivery = now,                 // STAGE 7 – system clock
                                EndDelivery = null,
                                CompletionType = null,
                                ShippingType = courier.ShippingType,
                                Distance = AirDistanceKm(cfg.Latitude, cfg.Longitude, chosen.Latitude, chosen.Longitude) // store distance
                            });
                        }
                              activeDeliveryByCourier[courier.Id] =
                               new DO.Delivery
                                 { 
                                 CourierId = courier.Id,
                                 OrderId = chosen.Id,
                                 StartDelivery = now
                                 };


                        changedCourierIds.Add(courier.Id);
                        changedOrderIds.Add(chosen.Id);
                        listChanged = true;

                        // Update local cache to avoid double assignment in same tick
                        orderHasActiveDelivery.Add(chosen.Id);

                        continue;
                    }

                    
                    //  Courier HAS active delivery
                    

                    // 10% chance manager cancels (only if not completed yet)
                    if (s_rand.NextDouble() < 0.10)
                    {
                        lock (AdminManager.BlMutex)
                        {
                            dal.Delivery.Update(activeDel with
                            {
                                EndDelivery = now,
                                CompletionType = DO.DeliveryCompletionType.Cancelled
                            });
                        }

                        changedCourierIds.Add(courier.Id);
                        changedOrderIds.Add(activeDel.OrderId);
                        listChanged = true;
                        continue;
                    }

                    // Check if enough time passed based on distance + speed + random buffer
                    var order = orders.FirstOrDefault(o => o.Id == activeDel.OrderId);
                    if (order == null)
                        continue;

                    double distanceKm = activeDel.Distance;
                    if (distanceKm <= 0)
                        distanceKm = AirDistanceKm(cfg.Latitude, cfg.Longitude, order.Latitude, order.Longitude);

                    double speedKmPerHour = courier.ShippingType switch
                    {
                        DO.ShippingType.Car => cfg.AvgSpeedCar,
                        DO.ShippingType.Motorcycle => cfg.AvgSpeedMoto,
                        DO.ShippingType.Bike => cfg.AvgSpeedBike,
                        _ => cfg.AvgSpeedWalk
                    };

                    // required minutes = distance/speed + random (0..10)
                    double requiredMinutes = CalcRequiredMinutes(distanceKm, speedKmPerHour) + s_rand.Next(0, 11);

                    if ((now - activeDel.StartDelivery) >= TimeSpan.FromMinutes(requiredMinutes))
                    {
                        // diversify completion types when finishing after "reasonable time"
                        // (mostly Provided, sometimes Cancelled)
                        var completion =
                            (s_rand.NextDouble() < 0.85)
                                ? DO.DeliveryCompletionType.Provided
                                : DO.DeliveryCompletionType.Cancelled;

                        lock (AdminManager.BlMutex)
                        {
                            dal.Delivery.Update(activeDel with
                            {
                                EndDelivery = now,
                                CompletionType = completion
                            });
                        }

                        changedCourierIds.Add(courier.Id);
                        changedOrderIds.Add(activeDel.OrderId);
                        listChanged = true;
                    }
                }

                // ---------- Notifications OUTSIDE lock ----------
                foreach (var cid in changedCourierIds)
                    Observers.NotifyItemUpdated(cid);

                foreach (var oid in changedOrderIds)
                    BL.Helpers.OrderManager.Observers.NotifyItemUpdated(oid);

                if (listChanged)
                {
                    Observers.NotifyListUpdated();
                    BL.Helpers.OrderManager.Observers.NotifyListUpdated();
                }

                await Task.CompletedTask;
            }
            finally
            {
                s_simulationMutex.UnsetInProgress();
            }
        }

        // ---- helpers (inside CourierManager) ----
        private static double CalcRequiredMinutes(double distanceKm, double speedKmPerHour)
        {
            if (speedKmPerHour <= 0) return double.MaxValue;
            return (distanceKm / speedKmPerHour) * 60.0;
        }

        private static double AirDistanceKm(double companyLat, double companyLon, double? orderLat, double? orderLon)
        {
            double lat2 = Convert.ToDouble(orderLat);
            double lon2 = Convert.ToDouble(orderLon);
            return DistanceInKm(companyLat, companyLon, lat2, lon2);
        }

        // Haversine
        private static double DistanceInKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0;
            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double DegreesToRadians(double deg) => deg * Math.PI / 180.0;



    }
}
