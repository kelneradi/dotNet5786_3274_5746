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

    // private static ICourier? s_courierDal;
    // private static IDelivery? s_deliveryDal;
    // private static IOrder? s_orderDal;
    // private static IConfig? s_configDal;
    private static IDal? s_dal;//Stage2

    private record CourierSeed(string FullName, string Email, int ID, UserRole courier, bool V);
    private record Client(string FullName, string PhoneNumber);
    private record Address(string FullAddress, double Latitude, double Longitude);

    private static readonly CourierSeed[] s_courierProfiles =
{
    new("Amiad Cohen", "amiadcohen1@gmail.com", 314785240, UserRole.Courier, true),
    new("Barak Giladi", "barakgilad2@gmail.com", 305412870, UserRole.Courier, true),
    new("Carmel Tzarfati", "carmeltzar3@gmail.com", 204586390, UserRole.Courier, true),
    new("Daniel Shahar", "danielsha4@gmail.com", 318746250, UserRole.Courier, true),
    new("Efrat Maimon", "efratmaim5@gmail.com", 275913680, UserRole.Courier, true),
    new("Galia Ben-David", "galiaben6@gmail.com", 306482710, UserRole.Courier, true),
    new("Haim Revivo", "haimreviv7@gmail.com", 298574160, UserRole.Courier, true),
    new("Inbal Shmueli", "inbalshmu8@gmail.com", 341982570, UserRole.Courier, true),
    new("Kobi Amar", "kobiamar_9@gmail.com", 287654930, UserRole.Courier, true),
    new("Liron Peretz", "lironperez0@gmail.com", 319875240, UserRole.Courier, true),
    new("Maayan Alon", "maayanalon1@gmail.com", 264913580, UserRole.Courier, true),
    new("Netanel Vardi", "netanelvar2@gmail.com", 308746910, UserRole.Courier, true),
    new("Ofri Cohen", "ofricohen3@gmail.com", 295837460, UserRole.Courier, true),
    new("Paz Levin", "pazlevin_4@gmail.com", 327461590, UserRole.Courier, false),
    new("Rina Barak", "rinabarak_5@gmail.com", 281964730, UserRole.Courier, true),
    new("Shai Turgeman", "shaiturge6@gmail.com", 314759280, UserRole.Courier, true),
    new("Tamar Keren", "tamarkere7@gmail.com", 269485310, UserRole.Courier, true),
    new("Uriel Gal", "urielgal_8@gmail.com", 302916840, UserRole.Courier, true),
    new("Yael Harpaz", "yaelharpa9@gmail.com", 289574610, UserRole.Courier, false),
    new("Zeev Kaduri", "zeevkadu20@gmail.com", 204586392, UserRole.Courier, true)
};


    private static readonly Client[] s_customerDirectory =
      {
        new("אורי לנדאו", "0523412785"),
        new("נועה הרשקוביץ", "0542189034"),
        new("דניאל גבע", "0509782316"),
        new("שירה צור", "0536749081"),
        new("רועי דביר", "0527164859"),
        new("אביגיל קליין", "0546723102"),
        new("אדם הלוי", "0503498275"),
        new("מיכל ביטון", "0524576390"),
        new("עומר סולומון", "0549872135"),
        new("טליה ארזי", "0507219836"),
        new("איתן בלום", "0536149278"),
        new("יעל דהן", "0526789345"),
        new("אלעד חן", "0509127839"),
        new("שני שגב", "0545623187"),
        new("תומר אוחנה", "0528719304"),
        new("רוני שפירא", "0502134971"),
        new("דוד ברגר", "0537842916"),
        new("הילה רוזן", "0529631740"),
        new("ליאור כהנוב", "0541092384"),
        new("אורן דניאל", "0507846239"),
        new("מאיה נבון", "0526749301"),
        new("עידו מזרחי", "0532187945"),
        new("שחר פרלמן", "0543219768"),
        new("קרן גולני", "0508963475"),
        new("עומר ויינשטיין", "0524512839"),
        new("לירון עמרם", "0536871902"),
        new("שירי וולף", "0545678934"),
        new("אבשלום רותם", "0502394718"),
        new("רותם ויזל", "0529348167"),
        new("יואב אשכנזי", "0531789642"),
        new("אורית פישר", "0543492870"),
        new("דניאל אזריה", "0509182374"),
        new("נעה ברעם", "0527845698"),
        new("תמר עטר", "0532891472"),
        new("יהודה אליאס", "0546217984"),
        new("אביגיל רגב", "0507812463"),
        new("ניצן שלו", "0524987194"),
        new("מאור פדלון", "0537619402"),
        new("ליאן הלר", "0548573906"),
        new("גיא אדרי", "0502149762"),
        new("דניאלה הרשקו", "0523478915"),
        new("מני עמר", "0536742107"),
        new("טליה ליפשיץ", "0548956703"),
        new("אביב שאול", "0507839158"),
        new("עומרית בן סימון", "0524358719"),
        new("עמית כץ", "0539421769"),
        new("אור רז", "0546398701"),
        new("שני ברזילי", "0502189742"),
        new("עידן הלפרין", "0529345173"),
        new("מאיה רוזנברג", "0531289479"),
        new("יובל כהנא", "0547621984"),
        new("מאור כהן", "0526014580"),
        new("דפנה לניאדו", "0504312987"),
        new("ישי רזניק", "0538932145"),
        new("איילה שלו", "0541209876"),
        new("תומר שמואל", "0526123987")
    };

    private static readonly Address[] s_knownAddresses =
        {
        new("רוטשילד 1, תל אביב", 32.062405, 34.770938),
        new("דיזנגוף 100, תל אביב", 32.080375, 34.774995),
        new("בן יהודה 200, תל אביב", 32.092210, 34.773930),
        new("אבן גבירול 71, תל אביב", 32.079210, 34.781820),
        new("ארלוזורוב 80, תל אביב", 32.086980, 34.781270),
        new("יפו 216, ירושלים", 31.784940, 35.204270),
        new("שלומציון המלכה 1, ירושלים", 31.780980, 35.220240),
        new("הלני המלכה 5, ירושלים", 31.780020, 35.223470),
        new("ממילא 8, ירושלים", 31.776880, 35.220980),
        new("קרן היסוד 36, ירושלים", 31.771950, 35.220000),
        new("הרצל 60, חיפה", 32.807820, 34.996260),
        new("העצמאות 45, חיפה", 32.819430, 34.998340),
        new("שדרות הציונות 20, חיפה", 32.812240, 34.990630),
        new("שדרות בן גוריון 45, חיפה", 32.822810, 34.989980),
        new("הרצל 91, ראשון לציון", 31.964430, 34.802760),
        new("ז׳בוטינסקי 16, ראשון לציון", 31.969520, 34.789780),
        new("יוסף לישנסקי 9, ראשון לציון", 31.982740, 34.770960),
        new("ויצמן 207, כפר סבא", 32.176640, 34.906820),
        new("סוקולוב 51, הרצליה", 32.164690, 34.843950),
        new("ארלוזורוב 2, רעננה", 32.184740, 34.869350),
        new("אחד העם 10, נתניה", 32.332580, 34.857520),
        new("הרצל 42, נתניה", 32.332040, 34.856010),
        new("הטייסים 60, חולון", 32.010710, 34.779890),
        new("סוקולוב 100, חולון", 32.015940, 34.773840),
        new("חיים עוזר 10, פתח תקווה", 32.090620, 34.886680),
        new("שטמפפר 30, פתח תקווה", 32.088690, 34.885240),
        new("ז׳בוטינסקי 90, בני ברק", 32.092880, 34.834640),
        new("הרצל 19, רמלה", 31.929520, 34.868960),
        new("הנשיא וייצמן 2, לוד", 31.951980, 34.895980),
        new("שדרות יצחק רבין 24, מודיעין", 31.899730, 35.010950),
        new("לב העיר 2, מודיעין", 31.900980, 35.006130),
        new("עמק דותן 32, מודיעין", 31.895680, 35.004640),
        new("עולי הגרדום 5, אשדוד", 31.801830, 34.650390),
        new("הרצל 1, אשקלון", 31.668970, 34.574360),
        new("שדרות שז\"ר 1, באר שבע", 31.252190, 34.791460),
        new("בן גוריון 40, באר שבע", 31.262250, 34.801100),
        new("הרצל 10, אילת", 29.555730, 34.950380),
        new("דוד שמעוני 10, רחובות", 31.893430, 34.811760),
        new("ויצמן 50, רחובות", 31.896820, 34.810650),
        new("סוקולוב 82, רמת השרון", 32.141640, 34.841140),
        new("ביאליק 76, רמת גן", 32.082520, 34.814280),
        new("כצנלסון 38, גבעתיים", 32.069930, 34.812820),
        new("ז׳בוטינסקי 7, בת ים", 32.018540, 34.748480),
        new("בלפור 45, בת ים", 32.015860, 34.750560),
        new("רופין 1, קריית אונו", 32.063520, 34.856560),
        new("דרך מנחם בגין 132, תל אביב", 32.071500, 34.792400),
        new("אחוזה 142, רעננה", 32.184200, 34.874900),
        new("העלייה השנייה 1, פתח תקווה", 32.084900, 34.887900),
        new("שדרות משה דיין 32, ראשון לציון", 31.976800, 34.781300),
        new("שדרות ירושלים 58, תל אביב", 32.054300, 34.760500),
        new("יהודה המכבי 80, תל אביב", 32.094900, 34.792500),
        new("שדרות הנשיא 127, חיפה", 32.811300, 34.986200)
    };

    private static readonly IReadOnlyDictionary<OrderType, IReadOnlyList<string>> s_menuByType =
        new Dictionary<OrderType, IReadOnlyList<string>>
        {
        {
            OrderType.Pastries,
            new[]
            {
                "קרואסון חמאה",
                "מאפה גבינה מלוח",
                "עוגת שמרים קינמון"
            }
        },
        {
            OrderType.Drinks,
            new[]
            {
                "קפה הפוך גדול",
                "מיץ תפוזים סחוט",
                "תערובת צמחים מרעננת"
            }
        },
        {
            OrderType.Salads,
            new[]
            {
                "סלט פומודורו וגבינת מוצרלה",
                "סלט בורגול ועדשים",
                "סלט קפרזה",
                "סלט קיסר"
            }
        },
        {
            OrderType.Sandwiches,
            new[]
            {
                "כריך גבינת עיזים ופלפלים קלויים",
                "כריך טונה קלאסי",
                "כריך חביתת ירק"
            }
        },
        {
            OrderType.Desserts,
            new[]
            {
                "פנקוטה עם רוטב פירות יער",
                "מוס שוקולד עשיר",
                "עוגת גבינה"
            }
        }
        };

    /// <summary>
    /// Seeds the data source with initial values.
    /// </summary>
    //public static void Do(IDal dal)//Stage 2
    public static void Do() //Stage 4
    {
        s_dal = DalApi.Factory.Get;

        ResetStorage();
        ConfigureCompanyProfile();
        PopulateCouriers();
        PopulateOrders();
    }


    //private static void AttachDalObjects(IDal dal) {
    //    //s_courierDal = courierDal ?? throw new NullReferenceException("DAL object can not be null!");
    //    //s_orderDal = orderDal ?? throw new NullReferenceException("DAL object can not be null!");
    //   // s_deliveryDal = deliveryDal ?? throw new NullReferenceException("DAL object can not be null!");
    //   // s_configDal = configDal ?? throw new NullReferenceException("DAL object can not be null!");
    //    s_dal = dal ?? throw new NullReferenceException("DAL object can not be null!");//Stage 2






    private static void ResetStorage()
    {
        //s_configDal!.Reset();
        //s_courierDal!.DeleteAll();
        //s_orderDal!.DeleteAll();
        //s_deliveryDal!.DeleteAll();
        s_dal!.ResetDB();//Stage 2
    }

    private static void ConfigureCompanyProfile()
    {
        s_dal!.Config.Clock = DateTime.Now;
        s_dal.Config.ManagerId = 216085746;
        s_dal.Config.ManagerPassword = "12345";
        s_dal.Config.CompanyAddress = "מתחם שרונה, תל אביב-יפו";
        s_dal.Config.Latitude = 32.0688;
        s_dal.Config.Longitude = 34.7865;
        s_dal.Config.MaxCompanyDeliveryDistance = 50;
        s_dal.Config.AvgSpeedCar = 35.6;
        s_dal.Config.AvgSpeedMoto = 32;
        s_dal.Config.AvgSpeedBike = 32;
        s_dal.Config.AvgSpeedWalk = 4.0;
        s_dal.Config.MaxDeliveryTime = new TimeSpan(1, 0, 0);
        s_dal.Config.RiskTime = new TimeSpan(0, 45, 0);
        s_dal.Config.InactiveTime = new TimeSpan(1, 30, 0);

        
        s_dal.Courier.Create(new Courier(
            Id:216085746,
            FullName: "System Manager",
            Phone: "0500000000",
            Mail: "manager@system.com",
            Password: "12345",
            Active: true,
            ShippingType: ShippingType.Car,
            MaximumPersonalDistanceForDelivery: null,
            StartWork: s_dal.Config.Clock,
            Role: UserRole.Manager,
            IsAdmin: true
        ));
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

            DateTime startWork = s_dal!.Config!.Clock.AddDays(-s_random.Next(90, 720));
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
                StartWork: startWork,
                Role: UserRole.Courier,
                IsAdmin: false);

            s_dal!.Courier.Create(courier);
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
        } while (s_dal!.Courier.Read(id) is not null);

        return id;
    }
    /// <summary>
    /// Generates a fixed batch of orders with diverse clients, addresses, and payloads.
    /// </summary>
    private static void PopulateOrders()
    {
        const int orderCount = 50;
        OrderType[] menuTypes = Enum.GetValues(typeof(OrderType)).Cast<OrderType>().ToArray();

        for (int index = 0; index < orderCount; index++)
        {
            Client client = s_customerDirectory[index % s_customerDirectory.Length];
            Address address = s_knownAddresses[s_random.Next(s_knownAddresses.Length)];

            OrderType type = menuTypes[index % menuTypes.Length];
            IReadOnlyList<string> descriptions = s_menuByType[type];
            string description = descriptions[s_random.Next(descriptions.Count)];
            var payload = GeneratePhysicalAttributes(type);

            DateTime createdAt = s_dal!.Config!.Clock
                .AddDays(-s_random.Next(0, 90))
                .AddHours(-s_random.Next(0, 48))
                .AddMinutes(-s_random.Next(0, 60));


            var seededOrder = new Order(
                Id: 0,
                Type: type,
                Description: description,
                Address: address.FullAddress,
                Latitude: address.Latitude,
                Longitude: address.Longitude,
                CustomerName: client.FullName,
                CustomerPhone: client.PhoneNumber,
                Volume: payload.Volume,
                Weight: payload.Weight,
                IsHot: payload.IsHot,
                CreatedAt: createdAt
            );

            s_dal!.Order.Create(seededOrder);
        }
    }



    private static (double Volume, double Weight, bool IsHot) GeneratePhysicalAttributes(OrderType type) => type switch
    {
        OrderType.Pastries => (Volume: Math.Round(0.12 + s_random.NextDouble() * 0.08, 3), Weight: Math.Round(0.5 + s_random.NextDouble() * 0.7, 2), IsHot: false),
        OrderType.Drinks => (Volume: Math.Round(0.05 + s_random.NextDouble() * 0.05, 3), Weight: Math.Round(0.3 + s_random.NextDouble() * 0.5, 2), IsHot: false),
        OrderType.Salads => (Volume: Math.Round(0.18 + s_random.NextDouble() * 0.12, 3), Weight: Math.Round(0.8 + s_random.NextDouble() * 0.6, 2), IsHot: false),
        OrderType.Sandwiches => (Volume: Math.Round(0.08 + s_random.NextDouble() * 0.07, 3), Weight: Math.Round(0.6 + s_random.NextDouble() * 0.6, 2), IsHot: false),
        OrderType.Desserts => (Volume: Math.Round(0.2 + s_random.NextDouble() * 0.15, 3), Weight: Math.Round(0.9 + s_random.NextDouble() * 0.8, 2), IsHot: true),
        _ => (Volume: 0.1, Weight: 1, IsHot: false)
    };
}