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
/// </summary>@@@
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

    // *** Courier Menu Functions ***

    private static void ShowCourierMenu()
    {
        NavigateMenu(
            "Courier menu",
            ("1", "Add Courier", AddCourier),
            ("2", "View Courier", DisplayCourier),
            ("3", "View All Couriers", DisplayAllCouriers),
            ("4", "Edit Courier", ModifyCourier),
            ("5", "Remove Courier", RemoveCourier),
            ("6", "Remove All Couriers", ClearCouriers)
        );
    }

    /// <summary>
    /// Registers a new courier by prompting the operator for all mandatory details.
    /// Validates input types and initializes the starting time with current system clock.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if any input is invalid.</exception>
    private static void AddCourier()
    {
        Console.Write("Enter Courier ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Console.Write("Enter Full Name: ");
        string fullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Password: ");
        string password = Console.ReadLine() ?? string.Empty;

        Console.Write("Is Active? (y/n): ");
        string activeInput = Console.ReadLine() ?? string.Empty;
        if (!string.Equals(activeInput, "y", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(activeInput, "n", StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Active status must be 'y' or 'n'!");
        bool active = string.Equals(activeInput, "y", StringComparison.OrdinalIgnoreCase);

        Console.Write("Enter Max Distance (leave empty for unlimited): ");
        string maxDistanceInput = Console.ReadLine() ?? string.Empty;
        double? maxDistance = null;
        if (!string.IsNullOrWhiteSpace(maxDistanceInput))
        {
            if (!double.TryParse(maxDistanceInput, out double parsedDistance))
                throw new FormatException("Max Distance is invalid!");
            maxDistance = parsedDistance;
        }

        string[] shippingOptions =
        {
            "Car",
            "Motorcycle",
            "Bike",
            "Foot"
        };
        Console.WriteLine("Select Delivery Method:");
        for (int i = 0; i < shippingOptions.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {shippingOptions[i]}");
        }
        string shippingInput = Console.ReadLine() ?? string.Empty;
        if (!int.TryParse(shippingInput, out int methodChoice) || methodChoice < 1 || methodChoice > shippingOptions.Length)
            throw new FormatException("Delivery method selection is invalid!");
        ShippingType shippingType = (ShippingType)(methodChoice - 1);

        DateTime startWork = s_dalConfig!.Clock;

        var courier = new Courier(
            Id: id,
            FullName: fullName,
            Phone: phone,
            Mail: email,
            Password: password,
            Active: active,
            ShippingType: shippingType,
            MaximumPersonalDistanceForDelivery: maxDistance,
            StartWork: startWork
        );

        s_dalCourier!.Create(courier);
        Console.WriteLine("Courier created successfully.");
    }

    /// <summary>
    /// Reads and displays a specific Courier by ID.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid or courier does not exist.</exception>
    private static void DisplayCourier()
    {
        Console.Write("Enter ID of Courier to Read: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Courier? courier = s_dalCourier!.Read(id);
        if (courier is null)
            throw new FormatException($"Courier with ID={id} does not exist");
        Console.WriteLine(courier);
    }

    /// <summary>
    /// Reads and displays all Couriers.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if no couriers are found.</exception>
    private static void DisplayAllCouriers()
    {
        List<Courier> couriers = s_dalCourier!.ReadAll();
        if (couriers.Count == 0)
            throw new FormatException("No couriers found.");

        Console.WriteLine("*** Couriers List ***");
        foreach (var courier in couriers)
        {
            Console.WriteLine(courier);
        }
        Console.WriteLine("*** End Of Couriers List ***");
    }

    /// <summary>
    /// Updates an existing courier’s details, keeping old values for any empty inputs.
    /// </summary>
    /// <exception cref="FormatException">Thrown if any input is invalid, or if the courier does not exist.</exception>
    private static void ModifyCourier()
    {
        Console.Write("Enter ID of Courier to Update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Courier? existing = s_dalCourier!.Read(id);
        if (existing is null)
            throw new FormatException($"Courier with ID: {id} does not exist");
        Console.WriteLine(existing);

        Console.Write($"Enter Starting Time (dd/mm/yyyy hh:mm:ss, Leave Empty to Keep '{existing.StartWork}'): ");
        string startingInput = Console.ReadLine() ?? string.Empty;
        DateTime startWork = existing.StartWork;
        if (!string.IsNullOrWhiteSpace(startingInput))
        {
            if (!DateTime.TryParse(startingInput, out startWork))
                throw new FormatException("Starting time is invalid!");
        }

        Console.Write($"Enter Full Name (Leave Empty to Keep '{existing.FullName}'): ");
        string fullNameInput = Console.ReadLine() ?? string.Empty;
        string fullName = string.IsNullOrWhiteSpace(fullNameInput) ? existing.FullName : fullNameInput;

        Console.Write($"Enter Phone Number (Leave Empty to Keep '{existing.Phone}'): ");
        string phoneInput = Console.ReadLine() ?? string.Empty;
        string phone = string.IsNullOrWhiteSpace(phoneInput) ? existing.Phone : phoneInput;

        Console.Write($"Enter Email (Leave Empty to Keep '{existing.Mail}'): ");
        string emailInput = Console.ReadLine() ?? string.Empty;
        string email = string.IsNullOrWhiteSpace(emailInput) ? existing.Mail : emailInput;

        Console.Write($"Enter Password (Leave Empty to Keep '{existing.Password}'): ");
        string passwordInput = Console.ReadLine() ?? string.Empty;
        string password = string.IsNullOrWhiteSpace(passwordInput) ? existing.Password : passwordInput;

        Console.Write($"Is Active? (y/n, Leave Empty to Keep '{existing.Active}'): ");
        string activeInput = Console.ReadLine() ?? string.Empty;
        bool active = string.IsNullOrWhiteSpace(activeInput)
            ? existing.Active
            : activeInput.Equals("y", StringComparison.OrdinalIgnoreCase);

        Console.Write($"Enter Max Distance (Leave Empty to Keep '{existing.MaximumPersonalDistanceForDelivery?.ToString() ?? "unlimited"}'): ");
        string maxDistInput = Console.ReadLine() ?? string.Empty;
        double? maxDistance = existing.MaximumPersonalDistanceForDelivery;
        if (!string.IsNullOrWhiteSpace(maxDistInput))
        {
            if (!double.TryParse(maxDistInput, out double parsedDistance))
                throw new FormatException("Max Distance is invalid!");
            maxDistance = parsedDistance;
        }

        string[] shippingMethodLabels =
        {
            "Car",
            "Motorcycle",
            "Bike",
            "Foot"
        };
        Console.WriteLine($"Select Delivery Method (Leave Empty to Keep '{existing.ShippingType}')");
        for (int i = 0; i < shippingMethodLabels.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {shippingMethodLabels[i]}");
        }
        string methodInput = Console.ReadLine() ?? string.Empty;
        ShippingType shippingType = existing.ShippingType;
        if (!string.IsNullOrWhiteSpace(methodInput))
        {
            if (!int.TryParse(methodInput, out int methodChoice) || methodChoice < 1 || methodChoice > shippingMethodLabels.Length)
                throw new FormatException("Delivery method selection is invalid!");
            shippingType = (ShippingType)(methodChoice - 1);
        }

        var updated = existing with
        {
            StartWork = startWork,
            FullName = fullName,
            Phone = phone,
            Mail = email,
            Password = password,
            Active = active,
            MaximumPersonalDistanceForDelivery = maxDistance,
            ShippingType = shippingType
        };

        s_dalCourier.Update(updated);

        Console.WriteLine("Courier updated successfully!");
    }

    /// <summary>
    /// Deletes a specific Courier by ID.
    /// The DAL delete function handles exception if the courier does not exist.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid.</exception>
    private static void RemoveCourier()
    {
        Console.Write("Enter Courier ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        s_dalCourier!.Delete(id);

        Console.WriteLine("Courier deleted successfully!");
    }

    /// <summary>
    /// Deletes all couriers.
    /// </summary>
    private static void ClearCouriers()
    {
        s_dalCourier!.DeleteAll();
        Console.WriteLine("All couriers were successfully deleted.");
    }

   
   ///*** Delivery Menu Functions ***

    private static void ShowDeliveryMenu()
    {
        NavigateMenu(
            "Delivery menu",
            ("1", "Add Delivery", AddDelivery),
            ("2", "View Delivery", DisplayDelivery),
            ("3", "View All Deliveries", DisplayAllDeliveries),
            ("4", "Edit Delivery", ModifyDelivery),
            ("5", "Remove Delivery", RemoveDelivery),
            ("6", "Remove All Deliveries", ClearDeliveries)
        );
    }

    /// <summary>
    /// Creates a new Delivery by Order ID input and finding a suitable courier.
    /// Validates input types and initializes the starting time with current system clock.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if any input is invalid.</exception>
    private static void AddDelivery()
    {
        Console.WriteLine("Enter Order ID: ");
        if (!int.TryParse(Console.ReadLine(), out int orderId))
            throw new FormatException("ID is invalid!");

        Order? order = s_dalOrder!.Read(orderId);
        if (order is null)
            throw new FormatException($"Order with {orderId} id does not exist");

        if (s_dalConfig!.Latitude is null || s_dalConfig.Longitude is null)
            throw new InvalidOperationException("Company coordinates are not configured.");

        double distance = CalculateDistance(order.Latitude, order.Longitude, s_dalConfig.Latitude.Value, s_dalConfig.Longitude.Value);
        var couriers = s_dalCourier!.ReadAll();
        DateTime start = s_dalConfig.Clock;
        DateTime predictedEnd = start + s_dalConfig.MaxDeliveryTime;

        Courier? courier = couriers
            .Where(c => c.Active &&
                        (c.MaximumPersonalDistanceForDelivery is null ||
                         distance <= c.MaximumPersonalDistanceForDelivery.Value))
            .FirstOrDefault(c => IsCourierAvailable(c.Id, start, predictedEnd));

        if (courier is null)
            throw new FormatException("There is no available courier for this delivery");

        var delivery = new Delivery(
            Id: 0,
            OrderId: orderId,
            CourierId: courier.Id,
            ShippingType: courier.ShippingType,
            StartDelivery: start,
            CurrentDistance: distance,
            CompletionType: null,
            EndDelivery: null
        );

        s_dalDelivery!.Create(delivery);
        Console.WriteLine("Delivery created successfully.");
    }

    /// <summary>
    /// Reads and displays a specific Delivery by ID.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid or delivery does not exist.</exception>
    private static void DisplayDelivery()
    {
        Console.Write("Enter ID of Delivery to Read: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Delivery? delivery = s_dalDelivery!.Read(id);
        if (delivery is null)
            throw new FormatException($"Courier with ID={id} does not exist");
        Console.WriteLine(delivery);
    }

    /// <summary>
    /// Reads and displays all Deliveries.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if no deliveries are found.</exception>
    private static void DisplayAllDeliveries()
    {
        List<Delivery> deliveries = s_dalDelivery!.ReadAll();
        if (deliveries.Count == 0)
            throw new FormatException("No deliveries found.");

        Console.WriteLine("*** Deliveries List ***");
        foreach (var delivery in deliveries)
        {
            Console.WriteLine(delivery);
        }
        Console.WriteLine("*** End Of Deliveries List ***");
    }

    private static void ModifyDelivery()
    {
        Console.Write("Enter ID of Delivery to Update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Delivery? existing = s_dalDelivery!.Read(id);
        if (existing is null)
            throw new Exception($"Delivery with ID: {id} does not exist");
        Console.WriteLine(existing);

        Console.Write($"Enter Order Id (Leave Empty to Keep '{existing.OrderId}'): ");
        string orderIdStr = Console.ReadLine() ?? string.Empty;
        int orderId = existing.OrderId;
        if (!string.IsNullOrWhiteSpace(orderIdStr))
        {
            if (!int.TryParse(orderIdStr, out orderId))
                throw new FormatException("Order ID is invalid!");
        }

        Console.Write($"Enter Courier Id (Leave Empty to Keep '{existing.CourierId}'): ");
        string courierIdStr = Console.ReadLine() ?? string.Empty;
        int courierId = existing.CourierId;
        if (!string.IsNullOrWhiteSpace(courierIdStr))
        {
            if (!int.TryParse(courierIdStr, out courierId))
                throw new FormatException("Courier ID is invalid!");
        }

        Console.WriteLine($"Select Delivery Method (Leave Empty to Keep '{existing.ShippingType}')");
        Console.WriteLine("1. Car");
        Console.WriteLine("2. Motorcycle");
        Console.WriteLine("3. Bicycle");
        Console.WriteLine("4. Walking");
        string methodInput = Console.ReadLine() ?? string.Empty;
        ShippingType shippingType = existing.ShippingType;
        if (!string.IsNullOrWhiteSpace(methodInput))
        {
            if (!int.TryParse(methodInput, out int methodChoice) || methodChoice < 1 || methodChoice > 4)
                throw new FormatException("Delivery method selection is invalid!");
            shippingType = (ShippingType)(methodChoice - 1);
        }

        Console.Write($"Enter Starting Delivery Time (dd/mm/yyyy hh:mm:ss, Leave Empty to Keep '{existing.StartDelivery}'): ");
        string startingInput = Console.ReadLine() ?? string.Empty;
        DateTime startDelivery = existing.StartDelivery;
        if (!string.IsNullOrWhiteSpace(startingInput))
        {
            if (!DateTime.TryParse(startingInput, out startDelivery))
                throw new FormatException("Starting time is invalid!");
        }

        Console.Write($"Enter Actual Distance (Leave Empty to Keep '{existing.CurrentDistance}'): ");
        string distanceInput = Console.ReadLine() ?? string.Empty;
        double? currentDistance = existing.CurrentDistance;
        if (!string.IsNullOrWhiteSpace(distanceInput))
        {
            if (!double.TryParse(distanceInput, out double parsedDistance))
                throw new FormatException("Actual Distance is invalid!");
            currentDistance = parsedDistance;
        }

        DeliveryCompletionType[] completionTypes = (DeliveryCompletionType[])Enum.GetValues(typeof(DeliveryCompletionType));
        Console.WriteLine($"Select Delivery Ending Type (Leave Empty to Keep '{existing.CompletionType}')");
        for (int i = 0; i < completionTypes.Length; i++)
            Console.WriteLine($"{i + 1}. {completionTypes[i]}");
        string completionInput = Console.ReadLine() ?? string.Empty;
        DeliveryCompletionType? completionType = existing.CompletionType;
        if (!string.IsNullOrWhiteSpace(completionInput))
        {
            if (!int.TryParse(completionInput, out int completionChoice) || completionChoice < 1 || completionChoice > completionTypes.Length)
                throw new FormatException("Delivery ending type selection is invalid!");
            completionType = completionTypes[completionChoice - 1];
        }

        Console.Write($"Enter Ending Delivery Time (dd/mm/yyyy hh:mm:ss, Leave Empty to Keep '{existing.EndDelivery}'): ");
        string endingInput = Console.ReadLine() ?? string.Empty;
        DateTime? endDelivery = existing.EndDelivery;
        if (!string.IsNullOrWhiteSpace(endingInput))
        {
            if (!DateTime.TryParse(endingInput, out DateTime parsedEnd))
                throw new FormatException("Ending time is invalid!");
            endDelivery = parsedEnd;
        }

        var updated = existing with
        {
            OrderId = orderId,
            CourierId = courierId,
            ShippingType = shippingType,
            StartDelivery = startDelivery,
            CurrentDistance = currentDistance,
            CompletionType = completionType,
            EndDelivery = endDelivery
        };

        s_dalDelivery.Update(updated);
        Console.WriteLine("Delivery updated successfully!");
    }

    /// <summary>
    /// Deletes a specific Delivery by ID.
    /// The DAL delete function handles exception if the delivery does not exist.
    /// </summary>
    /// <exception cref="FormatException">Throws exception if ID is invalid.</exception>
    private static void RemoveDelivery()
    {
        Console.Write("Enter Delivery ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        s_dalDelivery!.Delete(id);

        Console.WriteLine("Delivery deleted successfully!");
    }

    /// <summary>
    /// Deletes all Deliveries.
    /// </summary>
    private static void ClearDeliveries()
    {
        s_dalDelivery!.DeleteAll();
        Console.WriteLine("All deliveries were successfully deleted.");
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

    private static bool IsCourierAvailable(int courierId, DateTime windowStart, DateTime windowEnd)
    {
        return !s_dalDelivery!.ReadAll()
            .Where(delivery => delivery.CourierId == courierId)
            .Any(delivery =>
            {
                DateTime existingStart = delivery.StartDelivery;
                DateTime existingEnd = delivery.EndDelivery ?? DateTime.MaxValue;
                return windowStart < existingEnd && windowEnd > existingStart;
            });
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