using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

namespace DalTest;

/// <summary>
/// Seeds the in-memory DAL with deterministic-yet-varied sample data.
/// </summary>
public static class Initialization
{
    private static readonly Random s_random = new();

    private static ICourier? s_courierDal;
    private static IDelivery? s_deliveryDal;
    private static IOrder? s_orderDal;
    private static IConfig? s_configDal;

    private record CourierSeed(string FullName, string Email);
    private static readonly CourierSeed[] s_courierProfiles =
        {
        new("Amiad Cohen", "amiadcohen1@gmail.com"),
        new("Barak Giladi", "barakgilad2@gmail.com"),
        new("Carmel Tzarfati", "carmeltzar3@gmail.com"),
        new("Daniel Shahar", "danielsha4@gmail.com"),
        new("Efrat Maimon", "efratmaim5@gmail.com"),
        new("Galia Ben-David", "galiaben6@gmail.com"),
        new("Haim Revivo", "haimreviv7@gmail.com"),
        new("Inbal Shmueli", "inbalshmu8@gmail.com"),
        new("Kobi Amar", "kobiamar_9@gmail.com"),
        new("Liron Peretz", "lironperez0@gmail.com"),
        new("Maayan Alon", "maayanalon1@gmail.com"),
        new("Netanel Vardi", "netanelvar2@gmail.com"),
        new("Ofri Cohen", "ofricohen3@gmail.com"),
        new("Paz Levin", "pazlevin_4@gmail.com"),
        new("Rina Barak", "rinabarak_5@gmail.com"),
        new("Shai Turgeman", "shaiturge6@gmail.com"),
        new("Tamar Keren", "tamarkere7@gmail.com"),
        new("Uriel Gal", "urielgal_8@gmail.com"),
        new("Yael Harpaz", "yaelharpa9@gmail.com"),
        new("Zeev Kaduri", "zeevkadu20@gmail.com")
    };

    /// <summary>
    /// Seeds the data source with initial values.
    /// </summary>
    public static void Do(ICourier? courierDal, IOrder? orderDal, IDelivery? deliveryDal, IConfig? configDal)
    {
        AttachDalObjects(courierDal, orderDal, deliveryDal, configDal);
        ResetStorage();
        PopulateCouriers();
      
    }

    private static void AttachDalObjects(ICourier? courierDal, IOrder? orderDal, IDelivery? deliveryDal, IConfig? configDal)
    {
        s_courierDal = courierDal ?? throw new NullReferenceException("DAL object can not be null!");
        s_orderDal = orderDal ?? throw new NullReferenceException("DAL object can not be null!");
        s_deliveryDal = deliveryDal ?? throw new NullReferenceException("DAL object can not be null!");
        s_configDal = configDal ?? throw new NullReferenceException("DAL object can not be null!");
    }

    private static void ResetStorage()
    {
        s_configDal!.Reset();
        s_courierDal!.DeleteAll();
        s_orderDal!.DeleteAll();
        s_deliveryDal!.DeleteAll();
    }

    
    /// <summary>
    /// Creates seeded couriers with varied distance limits, credentials, and start dates.
    /// </summary>
    private static void PopulateCouriers()
    {
        const int minId = 100_000_000;
        const int maxId = 999_999_999;
        ShippingType[] shippingOptions = Enum.GetValues(typeof(ShippingType)).Cast<ShippingType>().ToArray();

        for (int i = 0; i < s_courierProfiles.Length; i++)
        {
            var profile = s_courierProfiles[i];
            int id = GenerateUniqueCourierId(minId, maxId);
            ShippingType shippingType = shippingOptions[i % shippingOptions.Length];

            double? personalDistance = shippingType switch
            {
                ShippingType.Car => s_random.Next(35, 51),
                ShippingType.Motorcycle => s_random.Next(30, 46),
                ShippingType.Bike => s_random.Next(10, 21),
                ShippingType.Foot => s_random.Next(2, 6),
                _ => null
            };

            DateTime startWork = s_configDal!.Clock.AddDays(-s_random.Next(90, 720));
            string phone = $"05{s_random.Next(0, 100000000):00000000}";
            string password = s_random.Next(10000000, 99999999).ToString();
            bool active = s_random.NextDouble() > 0.2;

            var courier = new Courier(
                Id: id,
                FullName: profile.FullName,
                Phone: phone,
                Mail: profile.Email,
                Password: password,
                Active: active,
                ShippingType: shippingType,
                MaximumPersonalDistanceForDelivery: personalDistance,
                StartWork: startWork
            );

            s_courierDal!.Create(courier);
        }
    }
    /// <summary>
    /// Produces a random courier identifier that is not yet in use.
    /// </summary>
    private static int GenerateUniqueCourierId(int minInclusive, int maxExclusive)
    {
        int id;
        do
        {
            id = s_random.Next(minInclusive, maxExclusive);
        } while (s_courierDal!.Read(id) is not null);

        return id;
    }

    private static (double Volume, double Weight, bool IsFragile) GeneratePhysicalAttributes(OrderType type) => type switch
    {
        OrderType.Pastries => (Volume: Math.Round(0.12 + s_random.NextDouble() * 0.08, 3), Weight: Math.Round(0.5 + s_random.NextDouble() * 0.7, 2), IsFragile: false),
        OrderType.Drinks => (Volume: Math.Round(0.05 + s_random.NextDouble() * 0.05, 3), Weight: Math.Round(0.3 + s_random.NextDouble() * 0.5, 2), IsFragile: false),
        OrderType.Salads => (Volume: Math.Round(0.18 + s_random.NextDouble() * 0.12, 3), Weight: Math.Round(0.8 + s_random.NextDouble() * 0.6, 2), IsFragile: false),
        OrderType.Sandwiches => (Volume: Math.Round(0.08 + s_random.NextDouble() * 0.07, 3), Weight: Math.Round(0.6 + s_random.NextDouble() * 0.6, 2), IsFragile: false),
        OrderType.Desserts => (Volume: Math.Round(0.2 + s_random.NextDouble() * 0.15, 3), Weight: Math.Round(0.9 + s_random.NextDouble() * 0.8, 2), IsFragile: true),
        _ => (Volume: 0.1, Weight: 1, IsFragile: false)
    };
}
