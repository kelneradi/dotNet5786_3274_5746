using System;
using System.Collections.Generic;
using System.Linq;
using Dal;
using DalApi;
using DO;

namespace DalTest;
/// <summary>
/// Main program class for DAL testing and console interaction.
/// Contains menus and auxiliary functions for managing Couriers, Orders, Deliveries, and Config.
/// </summary>
internal class Program
{
    // DAL interfaces for accessing data layer
    private static ICourier? s_dalCourier = new CourierImplementation();
    private static IOrder? s_dalOrder = new OrderImplementation();
    private static IDelivery? s_dalDelivery = new DeliveryImplementation();
    private static IConfig? s_dalConfig = new ConfigImplementation();

    /// <summary>
    /// Entry point of the program.
    /// Catches exceptions thrown during execution and displays them.
    /// </summary>
    static void Main(string[] args)
    {
        try
        {
            RunMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
        }
    }

    /// <summary>
    /// Displays the main menu and handles user choice to navigate to sub-menus or perform actions.
    /// </summary>
    private static void RunMainMenu()
    {
        NavigateMenu(
            "Main menu",
            "Exit application",
            ("1", "Couriers", ShowCourierMenu),
            ("2", "Orders", ShowOrderMenu),
            ("3", "Deliveries", ShowDeliveryMenu),
            ("4", "Config", ShowConfigMenu),
            ("5", "Initialize Database", () => Initialization.Do(s_dalCourier, s_dalOrder, s_dalDelivery, s_dalConfig)),
            ("6", "Reset Database", ResetDatabase)
        );
    }

   

    // *** Order Menu Functions ***

    private static void ShowOrderMenu()
    {
        NavigateMenu(
            "Order menu",
            ("1", "Add Order", AddOrder),
            ("2", "View Order", DisplayOrder),
            ("3", "View All Orders", DisplayAllOrders),
            ("4", "Edit Order", ModifyOrder),
            ("5", "Remove Order", RemoveOrder),
            ("6", "Remove All Orders", ClearOrders)
        );
    }

    /// <summary>
    /// Creates a new Order by prompting the user for input.
    /// Validates input types and initializes the starting time with current system clock.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if any input is invalid.</exception>
    private static void AddOrder()
    {
        Console.WriteLine("Select Order Type:");
        OrderType[] orderTypes = (OrderType[])Enum.GetValues(typeof(OrderType));
        for (int i = 0; i < orderTypes.Length; i++)
            Console.WriteLine($"{i + 1}. {orderTypes[i]}");

        if (!int.TryParse(Console.ReadLine(), out int typeChoice) || typeChoice < 1 || typeChoice > orderTypes.Length)
            throw new FormatException("Order type selection is invalid!");
        OrderType type = orderTypes[typeChoice - 1];

        Console.Write("Enter Description (optional): ");
        string? description = Console.ReadLine();

        Console.Write("Enter Address: ");
        string address = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Latitude: ");
        if (!double.TryParse(Console.ReadLine(), out double latitude))
            throw new FormatException("Latitude is invalid!");

        Console.Write("Enter Longitude: ");
        if (!double.TryParse(Console.ReadLine(), out double longitude))
            throw new FormatException("Longitude is invalid!");

        Console.Write("Enter Customer Name: ");
        string customerName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Customer Phone: ");
        string customerPhone = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Volume: ");
        if (!double.TryParse(Console.ReadLine(), out double volume))
            throw new FormatException("Volume is invalid!");

        Console.Write("Enter Weight: ");
        if (!double.TryParse(Console.ReadLine(), out double weight))
            throw new FormatException("Weight is invalid!");

        Console.Write("Is Fragile? (y/n): ");
        string fragileInput = Console.ReadLine() ?? string.Empty;
        if (!fragileInput.Equals("y", StringComparison.OrdinalIgnoreCase) &&
            !fragileInput.Equals("n", StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Fragile status must be 'y' or 'n'!");
        bool isFragile = fragileInput.Equals("y", StringComparison.OrdinalIgnoreCase);

        DateTime createdAt = s_dalConfig!.Clock;

        var order = new Order(
            Id: 0,
            Type: type,
            Description: string.IsNullOrWhiteSpace(description) ? null : description,
            Address: address,
            Latitude: latitude,
            Longitude: longitude,
            CustomerName: customerName,
            CustomerPhone: customerPhone,
            Volume: volume,
            Weight: weight,
            IsFragile: isFragile,
            CreatedAt: createdAt
        );

        s_dalOrder!.Create(order);
        Console.WriteLine("Order created successfully.");
    }

    /// <summary>
    /// Reads and displays a specific Order by ID.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid or order does not exist.</exception>
    private static void DisplayOrder()
    {
        Console.Write("Enter ID of Order to Read: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Order? order = s_dalOrder!.Read(id);
        if (order is null)
            throw new FormatException($"Order with ID={id} does not exist");
        Console.WriteLine(order);
    }

    /// <summary>
    /// Reads and displays all Orders.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if no orders are found.</exception>
    private static void DisplayAllOrders()
    {
        List<Order> orders = s_dalOrder!.ReadAll();
        if (orders.Count == 0)
            throw new FormatException("No orders found.");

        Console.WriteLine("*** Orders List ***");
        foreach (var order in orders)
        {
            Console.WriteLine(order);
        }
        Console.WriteLine("*** End Of Orders List ***");
    }

    /// <summary>
    /// Updates an existing order’s details, keeping old values for any empty inputs.
    /// </summary>
    /// <exception cref="FormatException">Thrown if any input is invalid, or if the order does not exist.</exception>
    private static void ModifyOrder()
    {
        Console.Write("Enter ID of Order to Update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Order? existing = s_dalOrder!.Read(id);
        if (existing is null)
            throw new FormatException($"Order with ID: {id} does not exist.");
        Console.WriteLine(existing);

        OrderType[] orderTypes = (OrderType[])Enum.GetValues(typeof(OrderType));
        Console.WriteLine($"Select Order Type (Leave Empty to Keep '{existing.Type}')");
        for (int i = 0; i < orderTypes.Length; i++)
            Console.WriteLine($"{i + 1}. {orderTypes[i]}");
        string typeInput = Console.ReadLine() ?? string.Empty;
        OrderType type = existing.Type;
        if (!string.IsNullOrWhiteSpace(typeInput))
        {
            if (!int.TryParse(typeInput, out int typeChoice) || typeChoice < 1 || typeChoice > orderTypes.Length)
                throw new FormatException("Order type selection is invalid!");
            type = orderTypes[typeChoice - 1];
        }

        Console.Write($"Enter Description (Leave Empty to Keep '{existing.Description ?? string.Empty}'): ");
        string descInput = Console.ReadLine() ?? string.Empty;
        string? description = string.IsNullOrWhiteSpace(descInput) ? existing.Description : descInput;

        Console.Write($"Enter Address (Leave Empty to Keep '{existing.Address}'): ");
        string addressInput = Console.ReadLine() ?? string.Empty;
        string address = string.IsNullOrWhiteSpace(addressInput) ? existing.Address : addressInput;

        Console.Write($"Enter Latitude (Leave Empty to Keep '{existing.Latitude}'): ");
        string latInput = Console.ReadLine() ?? string.Empty;
        double latitude = existing.Latitude;
        if (!string.IsNullOrWhiteSpace(latInput))
        {
            if (!double.TryParse(latInput, out latitude))
                throw new FormatException("Latitude is invalid!");
        }

        Console.Write($"Enter Longitude (Leave Empty to Keep '{existing.Longitude}'): ");
        string lonInput = Console.ReadLine() ?? string.Empty;
        double longitude = existing.Longitude;
        if (!string.IsNullOrWhiteSpace(lonInput))
        {
            if (!double.TryParse(lonInput, out longitude))
                throw new FormatException("Longitude is invalid!");
        }

        Console.Write($"Enter Customer Name (Leave Empty to Keep '{existing.CustomerName}'): ");
        string nameInput = Console.ReadLine() ?? string.Empty;
        string customerName = string.IsNullOrWhiteSpace(nameInput) ? existing.CustomerName : nameInput;

        Console.Write($"Enter Customer Phone (Leave Empty to Keep '{existing.CustomerPhone}'): ");
        string phoneInput = Console.ReadLine() ?? string.Empty;
        string customerPhone = string.IsNullOrWhiteSpace(phoneInput) ? existing.CustomerPhone : phoneInput;

        Console.Write($"Enter Volume (Leave Empty to Keep '{existing.Volume}'): ");
        string volumeInput = Console.ReadLine() ?? string.Empty;
        double volume = existing.Volume;
        if (!string.IsNullOrWhiteSpace(volumeInput))
        {
            if (!double.TryParse(volumeInput, out volume))
                throw new FormatException("Volume is invalid!");
        }

        Console.Write($"Enter Weight (Leave Empty to Keep '{existing.Weight}'): ");
        string weightInput = Console.ReadLine() ?? string.Empty;
        double weight = existing.Weight;
        if (!string.IsNullOrWhiteSpace(weightInput))
        {
            if (!double.TryParse(weightInput, out weight))
                throw new FormatException("Weight is invalid!");
        }

        Console.Write($"Is Fragile? (y/n, Leave Empty to Keep '{existing.IsFragile}'): ");
        string fragileInput = Console.ReadLine() ?? string.Empty;
        bool isFragile = string.IsNullOrWhiteSpace(fragileInput)
            ? existing.IsFragile
            : fragileInput.Equals("y", StringComparison.OrdinalIgnoreCase);

        Console.Write($"Enter CreatedAt (dd/mm/yyyy hh:mm:ss, Leave Empty to Keep '{existing.CreatedAt}'): ");
        string createdInput = Console.ReadLine() ?? string.Empty;
        DateTime createdAt = existing.CreatedAt;
        if (!string.IsNullOrWhiteSpace(createdInput))
        {
            if (!DateTime.TryParse(createdInput, out createdAt))
                throw new FormatException("CreatedAt time is invalid!");
        }

        var updated = existing with
        {
            Type = type,
            Description = description,
            Address = address,
            Latitude = latitude,
            Longitude = longitude,
            CustomerName = customerName,
            CustomerPhone = customerPhone,
            Volume = volume,
            Weight = weight,
            IsFragile = isFragile,
            CreatedAt = createdAt
        };

        s_dalOrder.Update(updated);
        Console.WriteLine("Order updated successfully!");
    }

    /// <summary>
    /// Deletes a specific Order by ID.
    /// The DAL delete function handles exception if the order does not exist.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid.</exception>
    private static void RemoveOrder()
    {
        Console.Write("Enter Order ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        s_dalOrder!.Delete(id);

        Console.WriteLine("Order deleted successfully!");
    }

    /// <summary>
    /// Deletes all Orders.
    /// </summary>
    private static void ClearOrders()
    {
        s_dalOrder!.DeleteAll();
        Console.WriteLine("All orders were successfully deleted.");
    }

   

    // === Config Menu Functions ===

    /// <summary>
    /// Displays the Config menu and allows the user to view and modify system configuration.
    /// </summary>
    private static void ShowConfigMenu()
    {
        NavigateMenu(
            "Config menu",
            ("1", "Show current Clock", DisplayCurrentClock),
            ("2", "Advance Clock by 1 Minute", AdvanceClockByMinute),
            ("3", "Advance Clock by 1 Hour", AdvanceClockByHour),
            ("4", "Advance Clock by 1 Day", AdvanceClockByDay),
            ("5", "Advance Clock by 1 Month", AdvanceClockByMonth),
            ("6", "Advance Clock by 1 Year", AdvanceClockByYear),
            ("7", "Set Clock to specific DateTime", SetClockToSpecificDateTime),
            ("8", "Set new value for a config variable", UpdateConfigValue),
            ("9", "Show current value of a config variable", DisplayConfigValue),
            ("10", "Reset Config", ResetConfigSettings)
        );
    }

    private static void DisplayCurrentClock() => Console.WriteLine($"Current Clock: {s_dalConfig!.Clock}");

    private static void AdvanceClockByMinute() => AdjustClock(clock => clock.AddMinutes(1), "Clock advanced by 1 minute.");

    private static void AdvanceClockByHour() => AdjustClock(clock => clock.AddHours(1), "Clock advanced by 1 hour.");

    private static void AdvanceClockByDay() => AdjustClock(clock => clock.AddDays(1), "Clock advanced by 1 day.");

    private static void AdvanceClockByMonth() => AdjustClock(clock => clock.AddMonths(1), "Clock advanced by 1 month.");

    private static void AdvanceClockByYear() => AdjustClock(clock => clock.AddYears(1), "Clock advanced by 1 year.");

    private static void AdjustClock(Func<DateTime, DateTime> adjustment, string confirmationMessage)
    {
        s_dalConfig!.Clock = adjustment(s_dalConfig.Clock);
        Console.WriteLine(confirmationMessage);
    }

    private static void ResetConfigSettings()
    {
        s_dalConfig!.Reset();
        Console.WriteLine("Config reset to default values.");
    }

    /// <summary>
    /// Sets the system clock to a specific DateTime entered by the user.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if the input format is invalid.</exception>
    private static void SetClockToSpecificDateTime()
    {
        Console.Write("Enter new date and time (dd/mm/yyyy hh:mm:ss): ");
        string input = Console.ReadLine() ?? "";

        if (!DateTime.TryParse(input, out DateTime newDateTime))
            throw new FormatException("DateTime format is invalid!");

        s_dalConfig!.Clock = newDateTime;
        Console.WriteLine($"Clock successfully set to: {s_dalConfig.Clock}");
    }

    /// <summary>
    /// Updates allowed configuration values: manager password or average delivery speeds.
    /// Only these fields can be changed, other config values remain protected.
    /// In order to maintain the integrity of the system.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if the input format is invalid.</exception>
    private static void UpdateConfigValue()
    {
        Console.WriteLine("*** Set Config Value ***");
        Console.WriteLine("1. Manager Password");
        Console.WriteLine("2. Avg Speed Car");
        Console.WriteLine("3. Avg Speed Moto");
        Console.WriteLine("4. Avg Speed Bike");
        Console.WriteLine("5. Avg Speed Walk");
        Console.Write("Choose option: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                // Request current password
                Console.Write("Enter current Manager Password: ");
                string? currentPass = Console.ReadLine();

                if (currentPass != s_dalConfig!.ManagerPassword)
                    throw new UnauthorizedAccessException("Incorrect manager password!");

                // If the password is correct, continue to request a new password.
                Console.Write("Enter new Manager Password: ");
                string? newPass = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newPass))
                {
                    s_dalConfig.ManagerPassword = newPass;
                    Console.WriteLine("Manager Password updated.");
                }
                else
                    Console.WriteLine("Password unchanged.");
                break;

            case "2":
                Console.Write("Enter new Avg Speed (Car): ");
                if (!double.TryParse(Console.ReadLine(), out double carSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dalConfig!.AvgSpeedCar = carSpeed;
                Console.WriteLine("Avg Speed (Car) updated.");
                break;

            case "3":
                Console.Write("Enter new Avg Speed (Moto): ");
                if (!double.TryParse(Console.ReadLine(), out double motoSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dalConfig!.AvgSpeedMoto = motoSpeed;
                Console.WriteLine("Avg Speed (Moto) updated.");
                break;

            case "4":
                Console.Write("Enter new Avg Speed (Bike): ");
                if (!double.TryParse(Console.ReadLine(), out double bikeSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dalConfig!.AvgSpeedBike = bikeSpeed;
                Console.WriteLine("Avg Speed (Bike) updated.");
                break;

            case "5":
                Console.Write("Enter new Avg Speed (Walk): ");
                if (!double.TryParse(Console.ReadLine(), out double walkSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dalConfig!.AvgSpeedWalk = walkSpeed;
                Console.WriteLine("Avg Speed (Walk) updated.");
                break;

            default:
                throw new ArgumentException("Invalid option.");
        }

    }

    /// <summary>
    /// Shows the value of configuration variables like average speeds and maximum distance.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if the option is invalid.</exception>
    private static void DisplayConfigValue()
    {
        Console.WriteLine("*** Show Config Value ***");
        Console.WriteLine("1. Manager ID");
        Console.WriteLine("2. Manager Password");
        Console.WriteLine("3. Max Company Delivery Distance");
        Console.WriteLine("4. Avg Speed Car");
        Console.WriteLine("5. Avg Speed Moto");
        Console.WriteLine("6. Avg Speed Bike");
        Console.WriteLine("7. Avg Speed Walk");
        Console.WriteLine("8. Max Delivery Time");
        Console.WriteLine("9. Risk Time");
        Console.WriteLine("10. Inactive Time");
        Console.WriteLine("11. Company Address");
        Console.WriteLine("12. Latitude");
        Console.WriteLine("13. Longitude");
        Console.Write("Choose option: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.WriteLine($"Manager ID: {s_dalConfig!.ManagerId}");
                break;
            case "2":
                Console.WriteLine($"Manager Password: {s_dalConfig!.ManagerPassword}");
                break;
            case "3":
                Console.WriteLine($"Max Company Delivery Distance: {s_dalConfig!.MaxCompanyDeliveryDistance}");
                break;
            case "4":
                Console.WriteLine($"Avg Speed Car: {s_dalConfig!.AvgSpeedCar}");
                break;
            case "5":
                Console.WriteLine($"Avg Speed Moto: {s_dalConfig!.AvgSpeedMoto}");
                break;
            case "6":
                Console.WriteLine($"Avg Speed Bike: {s_dalConfig!.AvgSpeedBike}");
                break;
            case "7":
                Console.WriteLine($"Avg Speed Walk: {s_dalConfig!.AvgSpeedWalk}");
                break;
            case "8":
                Console.WriteLine($"Max Delivery Time: {s_dalConfig!.MaxDeliveryTime}");
                break;
            case "9":
                Console.WriteLine($"Risk Time: {s_dalConfig!.RiskTime}");
                break;
            case "10":
                Console.WriteLine($"Inactive Time: {s_dalConfig!.InactiveTime}");
                break;
            case "11":
                Console.WriteLine($"Company Address: {s_dalConfig!.CompanyAddress}");
                break;
            case "12":
                Console.WriteLine($"Latitude: {s_dalConfig!.Latitude}");
                break;
            case "13":
                Console.WriteLine($"Longitude: {s_dalConfig!.Longitude}");
                break;
            default:
                throw new ArgumentException("Invalid option.");
        }
    }

    /// <summary>
    /// Resets all entities and set configuration to default values.
    /// </summary>
    private static void ResetDatabase()
    {
        try
        {
            // Delete all data from all entities
            s_dalCourier!.DeleteAll();
            s_dalOrder!.DeleteAll();
            s_dalDelivery!.DeleteAll();

            // Reset Config variables
            s_dalConfig!.Reset();

            Console.WriteLine("Database and configuration have been reset successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while resetting database: {ex.Message}");
            RunMainMenu();
        }
    }

    
    private static double CalculateDistance(double latitude1, double longtitude1, double latitude2, double longtitude2)
    {
        const double earthRadius = 6371d;
        double dLat = DegreesToRadians(latitude2 - latitude1);
        double dLon = DegreesToRadians(longtitude2 - longtitude1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(latitude1)) * Math.Cos(DegreesToRadians(latitude2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadius * c;
    }

    private static double DegreesToRadians(double angle) => Math.PI * angle / 180.0;

    private static void NavigateMenu(string title, params (string Key, string Label, Action Handler)[] options)
        => NavigateMenu(title, "Back to previous menu", options);

    private static void NavigateMenu(string title, string exitLabel, params (string Key, string Label, Action Handler)[] options)
    {
        bool exitRequested = false;
        while (!exitRequested)
        {
            Console.WriteLine();
            Console.WriteLine($"*** {title} ***");
            foreach (var (key, label, _) in options)
            {
                Console.WriteLine($"{key}. {label}");
            }
            Console.WriteLine($"0. {exitLabel}");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine() ?? string.Empty;
            if (choice == "0")
            {
                exitRequested = true;
                continue;
            }

            var match = options.FirstOrDefault(option => option.Key == choice);
            if (match.Key is null)
            {
                Console.WriteLine("Invalid option");
                continue;
            }

            try
            {
                match.Handler();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }
    }
}