using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;



namespace BITest;
internal class Program
{
   
    private static readonly IBl s_bl = BlApi.Factory.Get();

   
    private const string AdminId = "123456789";

    static void Main(string[] args)
    {
        Console.WriteLine("--- BL Test Program Started ---");

        try
        {
            s_bl.Admin.InitializeDB();

            
            Config currentConfig = s_bl.Admin.GetConfig();
            Console.WriteLine($"\nDatabase initialized. Max Range: {currentConfig.MaxRange}");

            MainMenu();
        }
        
        catch (BO.BlConfigException ex)
        {
            Console.WriteLine($"\n*** Configuration Error ({ex.GetType().Name}): {ex.Message} ***");
            Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
        }
        catch (BO.InvalidInputException ex)
        {
            Console.WriteLine($"\n*** Fatal Error during startup: {ex.Message} ***");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n*** General Fatal Error during startup: {ex.Message} ***");
        }
    }

    private static void MainMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n=========================");
            Console.WriteLine("=== BL Test Main Menu ===");
            Console.WriteLine("1. Admin Management (IAdmin)");
            Console.WriteLine("2. Courier Management (ICourier)");
            Console.WriteLine("3. Order Management (IOrder) - Not Implemented Yet");
            Console.WriteLine("0. Exit");
            Console.WriteLine("=========================");

            Console.Write("Enter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
                choice = -1;

            switch (choice)
            {
                case 1: AdminMenu(); break;
                case 2: CourierMenu(); break;
                case 3: Console.WriteLine("Order tests not implemented in BITest yet."); break;
                case 0: Console.WriteLine("Exiting BITest. Goodbye!"); break;
                default: Console.WriteLine("Invalid choice. Please try again."); break;
            }
        } while (choice != 0);
    }

    // ===============================================
    //                  Admin Menu (IAdmin)
    // ===============================================
    private static void AdminMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n--- Admin Management ---");
            Console.WriteLine("1. Get/Set Config");
            Console.WriteLine("2. Get/Forward Clock");
            Console.WriteLine("3. Initialize DB");
            Console.WriteLine("4. Reset DB");
            Console.WriteLine("0. Back to Main Menu");

            Console.Write("Enter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
                choice = -1;

            try
            {
                switch (choice)
                {
                    case 1: TestAdminConfig(); break;
                    case 2: TestClockManagement(); break;
                    case 3:
                        s_bl.Admin.InitializeDB();
                        Console.WriteLine("Database Initialized successfully.");
                        break;
                    case 4:
                        s_bl.Admin.ResetDB();
                        Console.WriteLine("Database Reset successfully.");
                        break;
                }
            }
            
            catch (BO.BlDoesNotExistException ex)
            {
                Console.WriteLine($"\n!!! BL Logic Error ({ex.GetType().Name}): {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message} !!!");
            }
            catch (BO.BLTemporaryNotAvailableException ex) 
            {
                Console.WriteLine($"\n!!! System Not Available ({ex.GetType().Name}): {ex.Message} !!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n!!! General Error: {ex.Message} !!!");
            }
        } while (choice != 0);
    }

    private static void TestAdminConfig()
    {
        Console.WriteLine("\n--- Config Management ---");
        Config config = s_bl.Admin.GetConfig();
        Console.WriteLine(config.ToString());

        Console.Write($"Enter new Max Range (Current: {config.MaxRange}): ");
        if (double.TryParse(Console.ReadLine(), out double newMaxRange))
        {
            try
            {
                Config newConfig = s_bl.Admin.GetConfig();
                newConfig.MaxRange = newMaxRange;

                s_bl.Admin.SetConfig(newConfig);
                Console.WriteLine($"Config updated. New Max Range: {s_bl.Admin.GetConfig().MaxRange}");
            }
            // תפיסת חריגת BL ספציפית: BlConfigException
            catch (BO.BlConfigException ex)
            {
                Console.WriteLine($"\n!!! Config Error ({ex.GetType().Name}): {ex.Message} !!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n!!! Error setting config: {ex.Message} !!!");
            }
        }
        else
        {
            Console.WriteLine("Invalid input for Max Range.");
        }
    }

    private static void TestClockManagement()
    {
        DateTime currentClock = s_bl.Admin.GetClock();
        Console.WriteLine($"\nCurrent System Clock: {currentClock}");

        Console.WriteLine("\nEnter unit to forward the clock:");
        Console.WriteLine("1. Minute\n2. Hour\n3. Day\n4. Year");
        Console.Write("Choice: ");

        if (int.TryParse(Console.ReadLine(), out int unitChoice))
        {
            try
            {
                TimeSpan timeToAdd = unitChoice switch
                {
                    1 => TimeSpan.FromMinutes(10),
                    2 => TimeSpan.FromHours(1),
                    3 => TimeSpan.FromDays(1),
                    4 => TimeSpan.FromDays(365),
                    _ => throw new ArgumentException("Invalid unit choice for clock forwarding.")
                };

                DateTime newClock = currentClock.Add(timeToAdd);
                s_bl.Admin.ForwardClock(newClock);

                Console.WriteLine($"Clock forwarded by {timeToAdd}. New Clock: {s_bl.Admin.GetClock()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n!!! Error forwarding clock: {ex.Message} !!!");
            }
        }
        else
        {
            Console.WriteLine("Invalid input for unit choice.");
        }
    }

    // ===============================================
    //                  Courier Menu (ICourier)
    // ===============================================
    private static void CourierMenu()
    {
        int choice;
        do
        {
            Console.WriteLine("\n--- Courier Management ---");
            Console.WriteLine("1. Add New Courier");
            Console.WriteLine("2. Get Courier Details (Read)");
            Console.WriteLine("3. Get Courier List (ReadAll)");
            Console.WriteLine("4. Update Courier");
            Console.WriteLine("5. Delete Courier");
            Console.WriteLine("0. Back to Main Menu");

            Console.Write("Enter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
                choice = -1;

            try
            {
                switch (choice)
                {
                    case 1: TestAddCourier(AdminId); break;
                    case 2: TestGetCourierDetails(AdminId); break;
                    case 3: TestGetCourierList(AdminId); break;
                    case 4: TestUpdateCourier(AdminId); break;
                    case 5: TestDeleteCourier(AdminId); break;
                }
            }
            
            catch (BO.BlDoesNotExistException ex)
            {
                Console.WriteLine($"\n!!! BL Logic Error ({ex.GetType().Name}): {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message} !!!");
            }
            
            catch (BO.InvalidInputException ex)
            {
                Console.WriteLine($"\n!!! BL Validation Error ({ex.GetType().Name}): {ex.Message} !!!");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message} !!!");
            }
            catch (BO.BLTemporaryNotAvailableException ex) 
            {
                Console.WriteLine($"\n!!! System Not Available ({ex.GetType().Name}): {ex.Message} !!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n!!! General Error: {ex.Message} !!!");
            }
        } while (choice != 0);
    }

    private static void TestGetCourierDetails(string requesterId)
    {
        Console.Write("Enter Courier ID: ");
        string id = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(id, out _))
            throw new ArgumentException("ID must be a number.");

        BO.Courier courier = s_bl.Couriers.GetCourierDetails(requesterId, id);

        Console.WriteLine("\n--- Courier Details ---");
        Console.WriteLine(courier);
    }

    private static void TestGetCourierList(string requesterId)
    {
        
        Console.WriteLine("\n--- Full Courier List (Sorted by ID) ---");
        IEnumerable<BO.CourierInList> allCouriers = s_bl.Couriers.GetCourierList(requesterId);
        foreach (var c in allCouriers)
        {
            Console.WriteLine(c);
        }

       
        Console.WriteLine("\n--- Active Couriers Only ---");
        IEnumerable<BO.CourierInList> activeCouriers = s_bl.Couriers.GetCourierList(
            requesterId,
            isActiveFilter: true,
            sortBy: CourierListSortBy.ByName // שימוש ב-ENUM שהוגדר
        );
        foreach (var c in activeCouriers)
        {
            Console.WriteLine(c);
        }
    }

    private static void TestAddCourier(string requesterId)
    {
        Console.WriteLine("\n--- Add New Courier ---");
        Console.Write("Enter ID (e.g., 987654321): ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new ArgumentException("ID must be a number.");

        Console.Write("Enter Full Name: ");
        string fullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Phone (e.g., 0501234567): ");
        string phone = Console.ReadLine() ?? string.Empty;

        
        BO.Courier newCourier = new BO.Courier
        {
            Id = id,
            FullName = fullName,
            Phone = phone,
            Mail = "placeholder@test.com",
            Password = "A_Strong_Password1!",
            Active = true,
            ShippingType = ShippingType.Car, 
            MaximumPersonalDistanceForDelivery = 50,
            StartWork = s_bl.Admin.GetClock(),
            Role = UserRole.Courier 
        };

        s_bl.Couriers.AddCourier(requesterId, newCourier);
        Console.WriteLine($"Courier {newCourier.Id} added successfully.");

        
        Console.WriteLine("\n--- Testing 'Already Exists' Failure (Expects BlDoesNotExistException) ---");
        s_bl.Couriers.AddCourier(requesterId, newCourier);
    }

    private static void TestUpdateCourier(string requesterId)
    {
        Console.Write("Enter Courier ID to Update: ");
        string id = Console.ReadLine() ?? string.Empty;

        BO.Courier courier = s_bl.Couriers.GetCourierDetails(requesterId, id);

        string oldPhone = courier.Phone ?? "";
        Console.Write($"Enter new Phone (Current: {oldPhone}): ");
        string newPhone = Console.ReadLine() ?? string.Empty;
        courier.Phone = newPhone;

        s_bl.Couriers.UpdateCourier(requesterId, courier);
        Console.WriteLine($"Courier {id} updated successfully. New Phone: {s_bl.Couriers.GetCourierDetails(requesterId, id).Phone}");

        
        Console.WriteLine("\n--- Testing 'Invalid Phone Format' Failure (Expects InvalidInputException) ---");
        courier.Phone = "123";
        s_bl.Couriers.UpdateCourier(requesterId, courier);
    }

    private static void TestDeleteCourier(string requesterId)
    {
        Console.Write("Enter Courier ID to Delete: ");
        string id = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(id, out _))
            throw new ArgumentException("ID must be a number.");

        s_bl.Couriers.DeleteCourier(requesterId, id);
        Console.WriteLine($"Courier {id} deleted successfully.");
    }
}