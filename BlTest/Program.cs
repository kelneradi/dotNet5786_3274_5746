using Helpers;
using BL;
using BlApi;
using BO;

namespace BLTest;

internal class Program
{
    static IBl bl = Factory.Get();
    
    static void Main(string[] args)
    {

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BL TEST - Main Menu ===");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Order");
            Console.WriteLine("3. Courier");
            Console.WriteLine("0. Exit");
            Console.Write("Choose option: ");

            switch (Console.ReadLine())
            {
                case "1": AdminMenu(); break;
                case "2": OrderMenu(); break;
                case "3": CourierMenu(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    // ===================== ADMIN MENU =====================
    static void AdminMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("---- Admin Menu ----");
            Console.WriteLine("1. ResetDB");
            Console.WriteLine("2. InitializeDB");
            Console.WriteLine("3. ForwardClock");
            Console.WriteLine("4. GetClock");
            Console.WriteLine("5. GetConfig");
            Console.WriteLine("6. SetConfig");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AdminManager.ResetDB();
                    Pause("ResetDB called.");
                    break;

                case "2":
                    AdminManager.InitializeDB();
                    Pause("InitializeDB called.");
                    break;

                case "3":
                    Console.Write("Enter minutes to advance: ");
                    if (!int.TryParse(Console.ReadLine(), out int minutes))
                    {
                        Pause("Invalid number.");
                        break;
                    }
                    AdminManager.UpdateClock(AdminManager.Now.AddMinutes(minutes));
                    Pause("Clock forwarded.");
                    break;

                case "4":
                    Pause($"Clock = {AdminManager.Now}");
                    break;

                case "5":
                    var cfg = AdminManager.GetConfig();
                    Pause(cfg.ToString()!);
                    break;

                case "6":
                    SetConfigMenu();
                    break;

                case "0": return;

                default: Pause("Invalid choice."); break;
            }
        }
    }

    static void SetConfigMenu()
    {
        var cfg = AdminManager.GetConfig();

        Console.Write("Enter MaxRange: ");
        if (!double.TryParse(Console.ReadLine(), out double maxRange))
        {
            Pause("Invalid number.");
            return;
        }
        cfg.MaxRange = maxRange;

        Console.Write("Enter Manager ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid ID.");
            return;
        }
        cfg.ManagerId = id;

        Console.Write("Enter Manager Password: ");
        cfg.ManagerPassword = Console.ReadLine()!;

        AdminManager.SetConfig(cfg);
        Pause("Config updated.");
    }

    // ORDER MENU
    static void OrderMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("---- Order Menu ----");
            Console.WriteLine("1. GetOrderSummary");
            Console.WriteLine("2. ListOrder");
            Console.WriteLine("3. ReadOrderDetails");
            Console.WriteLine("4. UpdateOrder");
            Console.WriteLine("5. CancelOrder");
            Console.WriteLine("6. DeleteOrder");
            Console.WriteLine("7. AddOrder");
            Console.WriteLine("8. SelectOrderForTreatment");
            Console.WriteLine("9. EndTreatmentOfOrder");
            Console.WriteLine("10. GetClosedOrdersByCourier");
            Console.WriteLine("11. GetOpenOrdersByCourier");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1": DoGetOrderSummary(); break;
                    case "2": DoListOrders(); break;
                    case "3": DoReadOrderDetails(); break;
                    case "4": DoUpdateOrder(); break;
                    case "5": DoCancelOrder(); break;
                    case "6": DoDeleteOrder(); break;
                    case "7": DoAddOrder(); break;
                    case "8": DoSelectOrderForTreatment(); break;
                    case "9": DoEndTreatmentOfOrder(); break;
                    case "10": DoClosedOrdersByCourier(); break;
                    case "11": DoOpenOrdersByCourier(); break;
                    case "0": return;
                    default: Pause("Invalid choice."); break;
                }
            }
            catch (Exception ex)
            {
                Pause($"Error: {ex.Message}");
            }
        }
    }

    static void DoGetOrderSummary()
    {
        Console.Write("Admin ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid ID.");
            return;
        }

        var arr = bl.Orders.GetOrderSummary(id);
        Pause($"Summary length: {arr.Length}");
    }

    static void DoListOrders()
    {
        Console.Write("Admin ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid ID.");
            return;
        }

        var list = bl.Orders.ReadAll(id).ToList();
        if (!list.Any())
        {
            Pause("No orders found.");
            return;
        }


        foreach (var o in list)
        {
            Console.WriteLine(
                $"OrderId: {o.OrderId}, " +
                $"Customer: {o.CustomerName}, " +
                $"Status: {o.OrderStatus}, " +
                $"Type: {o.Type}"
            );
        }


        Pause();

    }

    static void DoReadOrderDetails()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid.");
            return;
        }

        var o = bl.Orders.Read(requester, id);
        Pause(o.ToString()!);
    }

    static void DoUpdateOrder()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid.");
            return;
        }

        var o = bl.Orders.Read(requester, id);
        if (o == null)
        {
            Pause("Order not found.");
            return;
        }

        Console.Write("New address: ");
        o.Address = Console.ReadLine()!;

        bl.Orders.UpdateOrder(requester, o);
        Pause("Order updated.");
    }

    static void DoCancelOrder()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid.");
            return;
        }

        bl.Orders.CancelOrder(requester, id);
        Pause("Cancelled.");
    }

    static void DoDeleteOrder()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid.");
            return;
        }

        bl.Orders.DeleteOrder(requester, id);
        Pause("Deleted.");
    }

    static void DoAddOrder()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.WriteLine("Select order type:");
        Console.WriteLine("1. Drinks");
        Console.WriteLine("2. Sandwiches");
        Console.WriteLine("3. Salads");
        Console.WriteLine("4. Pastries");
        Console.WriteLine("5. Desserts");
        Console.Write("Choose (comma separated, e.g. 1,2): ");

        string input = Console.ReadLine()!;
        var parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
        {
            Pause("Invalid type.");
            return;
        }

        List<BO.OrderType> types = new();

        foreach (var part in parts)
        {
            if (!int.TryParse(part.Trim(), out int choice) || choice < 1 || choice > 5)
            {
                Pause("Invalid order type selection.");
                return;
            }

            types.Add((BO.OrderType)(choice - 1));
        }

        Console.Write("Customer name: ");
        string name = Console.ReadLine()!;

        Console.Write("Customer phone: ");
        string phone = Console.ReadLine()!;

        Console.Write("Address: ");
        string address = Console.ReadLine()!;

        foreach (var type in types)
        {
            BO.Order o = new()
            {
                CustomerName = name,
                CustomerPhone = phone,
                Address = address,
                CreatedAt = DateTime.Now,
                Type = type
            };

            bl.Orders.AddOrder(requester, o);
        }

        Pause($"Orders added: {types.Count}");
    }


    static void DoSelectOrderForTreatment()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courier))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int order))
        {
            Pause("Invalid.");
            return;
        }

        bl.Orders.SelectOrderForDelivery(requester, courier, order);
        Pause("Selected.");
    }

    static void DoEndTreatmentOfOrder()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requester))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courier))
        {
            Pause("Invalid.");
            return;
        }

        Console.Write("Delivery ID: ");
        if (!int.TryParse(Console.ReadLine(), out int delivery))
        {
            Pause("Invalid.");
            return;
        }

        bl.Orders.CompleteDelivery(requester, courier, delivery);
        Pause("Completed.");
    }

    static void DoClosedOrdersByCourier()
    {
        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courier))
        {
            Pause("Invalid.");
            return;
        }

        var list = bl.Orders.GetClosedDeliveriesForCourier(0, courier, null, null);
        foreach (var o in list)
            Console.WriteLine(o);
        Pause();
    }

    static void DoOpenOrdersByCourier()
    {
        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courier))
        {
            Pause("Invalid.");
            return;
        }

        var list = bl.Orders.GetOpenOrdersForCourier(0, courier, null, null);
        foreach (var o in list)
            Console.WriteLine(o);
        Pause();
    }

    // COURIER MENU
    static void CourierMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("---- Courier Menu ----");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. GetCouriersList");
            Console.WriteLine("3. GetCourierDetails");
            Console.WriteLine("4. AddNewCourier");
            Console.WriteLine("5. UpdateCourier");
            Console.WriteLine("6. DeleteCourier");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");

            switch (Console.ReadLine())
            {
                case "1": DoCourierLogin(); break;
                case "2": DoCourierList(); break;
                case "3": DoCourierDetails(); break;
                case "4": DoAddCourier(); break;
                case "5": DoUpdateCourier(); break;
                case "6": DoDeleteCourier(); break;
                case "0": return;
                default: Pause("Invalid choice."); break;
            }
        }
    }

    static void DoCourierLogin()
    {
        Console.Write("ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Pause("Invalid ID.");
            return;
        }

        Console.Write("Password: ");
        string pass = Console.ReadLine()!;

        var role = bl.Couriers.Login(id, pass);
        Pause($"Logged in as: {role}");
    }

    static void DoCourierList()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requesterId))
        {
            Pause("Invalid ID.");
            return;
        }

        var list = bl.Couriers.ReadAll(requesterId);
        foreach (var c in list)
            Console.WriteLine(c);

        Pause();
    }

    static void DoCourierDetails()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requesterId))
        {
            Pause("Invalid ID.");
            return;
        }

        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courierId))
        {
            Pause("Invalid courier ID.");
            return;
        }

        var c = bl.Couriers.GetCourierDetails(requesterId, courierId);
        Pause(c.ToString()!);
    }

    static void DoAddCourier()
    {
        Console.Write("Requester ID (admin): ");
        if (!int.TryParse(Console.ReadLine(), out int requesterId))
        {
            Pause("Invalid ID.");
            return;
        }

        BO.Courier c = new()
        {
            Id = 999999999,
            FullName = "New Courier",
            Phone = "0500000000",
            Mail = "a@b.com",
            Password = "1234",
            ShippingType = BO.ShippingType.Car,
            Active = true
        };

        bl.Couriers.AddCourier(requesterId, c);
        Pause("Courier added.");
    }

    static void DoUpdateCourier()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requesterId))
        {
            Pause("Invalid ID.");
            return;
        }

        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courierId))
        {
            Pause("Invalid courier ID.");
            return;
        }

        var c = bl.Couriers.Read(requesterId, courierId);
        if (c == null)
        {
            Pause("Courier not found.");
            return;
        }

        Console.Write("New phone: ");
        c.Phone = Console.ReadLine()!;

        bl.Couriers.UpdateCourier(requesterId, c);
        Pause("Courier updated.");
    }

    static void DoDeleteCourier()
    {
        Console.Write("Requester ID: ");
        if (!int.TryParse(Console.ReadLine(), out int requesterId))
        {
            Pause("Invalid ID.");
            return;
        }

        Console.Write("Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courierId))
        {
            Pause("Invalid courier ID.");
            return;
        }

        bl.Couriers.DeleteCourier(requesterId, courierId);
        Pause("Courier deleted.");
    }


    static void Pause(string msg = "")
    {
        if (msg != "")
            Console.WriteLine(msg);
        Console.WriteLine("Press ENTER to continue...");
        Console.ReadLine();
    }
}
