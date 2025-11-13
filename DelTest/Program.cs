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
    //private static ICourier? s_dalCourier = new CourierImplementation();
    //private static IOrder? s_dalOrder = new OrderImplementation();
    //private static IDelivery? s_dalDelivery = new DeliveryImplementation();
    //private static IConfig? s_dalConfig = new ConfigImplementation();
    static readonly IDal s_dal = new DalList(); //Stage 2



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
            ("5", "Initialize Database", () => Initialization.Do(s_dal)),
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

        DateTime startWork = s_dal!.Config.Clock;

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

        s_dal!.Courier.Create(courier);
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

        Courier? courier = s_dal.Courier.Read(id);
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
        List<Courier> couriers = s_dal!.Courier.ReadAll();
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

        Courier? existing = s_dal!.Courier.Read(id);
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

        s_dal!.Courier.Update(updated);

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

        s_dal!.Courier.Delete(id);

        Console.WriteLine("Courier deleted successfully!");
    }

    /// <summary>
    /// Deletes all couriers.
    /// </summary>
    private static void ClearCouriers()
    {
        s_dal!.Courier.DeleteAll();
        Console.WriteLine("All couriers were successfully deleted.");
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

        Console.Write("Is Hot? (y/n): ");
        string HotInput = Console.ReadLine() ?? string.Empty;
        if (!HotInput.Equals("y", StringComparison.OrdinalIgnoreCase) &&
            !HotInput.Equals("n", StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Hot status must be 'y' or 'n'!");
        bool isHot = HotInput.Equals("y", StringComparison.OrdinalIgnoreCase);

        DateTime createdAt = s_dal!.Config.Clock;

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
            IsHot: isHot,
            CreatedAt: createdAt
        );

        s_dal!.Order.Create(order);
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

        Order? order = s_dal!.Order.Read(id);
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
        List<Order> orders = s_dal!.Order.ReadAll();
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

        Order? existing = s_dal.Order.Read(id);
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

        Console.Write($"Is Hot? (y/n, Leave Empty to Keep '{existing.IsHot}'): ");
        string fragileInput = Console.ReadLine() ?? string.Empty;
        bool isFragile = string.IsNullOrWhiteSpace(fragileInput)
            ? existing.IsHot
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
            IsHot = isHot,
            CreatedAt = createdAt
        };

        s_dal.Order.Update(updated);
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

        s_dal!.Order.Delete(id);

            Console.WriteLine("Order deleted successfully!");
        }

    /// <summary>
    /// Deletes all Orders.
    /// </summary>
    private static void ClearOrders()
    {
        s_dal!.Order.DeleteAll();
        Console.WriteLine("All orders were successfully deleted.");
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

        Order? order = s_dal!.Order.Read(orderId);
        if (order is null)
            throw new FormatException($"Order with {orderId} id does not exist");

        if (s_dal!.Config.Latitude is null || s_dal!.Config.Longitude is null)
            throw new InvalidOperationException("Company coordinates are not configured.");

        double distance = CalculateDistance(order.Latitude, order.Longitude, s_dal.Config.Latitude.Value, s_dal.Config.Longitude.Value);
        var couriers = s_dal!.Courier.ReadAll();
        DateTime start = s_dal!.Config.Clock;
        DateTime predictedEnd = start + s_dal.Config.MaxDeliveryTime;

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

        s_dal!.Delivery.Create(delivery);
        Console.WriteLine("Delivery created successfully.");
    }

    private static void DisplayDelivery()
    {
        Console.Write("Enter ID of Delivery to Read: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            throw new FormatException("ID is invalid!");

        Delivery? delivery = s_dal!.Delivery.Read(id);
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
        List<Delivery> deliveries = s_dal!.Delivery.ReadAll();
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

        Delivery? existing = s_dal!.Delivery.Read(id);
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

        s_dal!.Delivery.Update(updated);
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

        s_dal!.Delivery.Delete(id);

        Console.WriteLine("Delivery deleted successfully!");
    }

    /// <summary>
    /// Deletes all Deliveries.
    /// </summary>
    private static void ClearDeliveries()
    {
        s_dal!.Delivery.DeleteAll();
        Console.WriteLine("All deliveries were successfully deleted.");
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

    private static void DisplayCurrentClock() => Console.WriteLine($"Current Clock: {s_dal.Config.Clock}");

        private static void AdvanceClockByMinute() => AdjustClock(clock => clock.AddMinutes(1), "Clock advanced by 1 minute.");

        private static void AdvanceClockByHour() => AdjustClock(clock => clock.AddHours(1), "Clock advanced by 1 hour.");

        private static void AdvanceClockByDay() => AdjustClock(clock => clock.AddDays(1), "Clock advanced by 1 day.");

        private static void AdvanceClockByMonth() => AdjustClock(clock => clock.AddMonths(1), "Clock advanced by 1 month.");

        private static void AdvanceClockByYear() => AdjustClock(clock => clock.AddYears(1), "Clock advanced by 1 year.");

    private static void AdjustClock(Func<DateTime, DateTime> adjustment, string confirmationMessage)
    {
        s_dal.Config.Clock = adjustment(s_dal!.Config.Clock);
        Console.WriteLine(confirmationMessage);
    }

    private static void ResetConfigSettings()
    {
        s_dal!.Config.Reset();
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

        s_dal!.Config.Clock = newDateTime;
        Console.WriteLine($"Clock successfully set to: {s_dal.Config.Clock}");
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
            Console.WriteLine("2. Average Speed Car");
            Console.WriteLine("3. Average Speed motorcycle");
            Console.WriteLine("4. Average Speed Bike");
            Console.WriteLine("5. Average Speed Foot");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    // Request current password
                    Console.Write("Enter current Manager Password: ");
                    string? currentPass = Console.ReadLine();

                if (currentPass != s_dal!.Config.ManagerPassword)
                    throw new UnauthorizedAccessException("Incorrect manager password!");

                    // If the password is correct, continue to request a new password.
                    Console.Write("Enter new Manager Password: ");
                    string? newPass = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newPass))
                {
                    s_dal!.Config.ManagerPassword = newPass;
                    Console.WriteLine("Manager Password updated.");
                }
                else
                    Console.WriteLine("Password unchanged.");
                break;

            case "2":
                Console.Write("Enter new Avg Speed (Car): ");
                if (!double.TryParse(Console.ReadLine(), out double carSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dal!.Config.AvgSpeedCar = carSpeed;
                Console.WriteLine("Avg Speed (Car) updated.");
                break;

            case "3":
                Console.Write("Enter new Avg Speed (Moto): ");
                if (!double.TryParse(Console.ReadLine(), out double motoSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dal!.Config.AvgSpeedMoto = motoSpeed;
                Console.WriteLine("Avg Speed (Moto) updated.");
                break;

            case "4":
                Console.Write("Enter new Avg Speed (Bike): ");
                if (!double.TryParse(Console.ReadLine(), out double bikeSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dal!.Config.AvgSpeedBike = bikeSpeed;
                Console.WriteLine("Avg Speed (Bike) updated.");
                break;

            case "5":
                Console.Write("Enter new Avg Speed (Walk): ");
                if (!double.TryParse(Console.ReadLine(), out double walkSpeed))
                    throw new FormatException("Invalid speed value!");
                s_dal!.Config.AvgSpeedWalk = walkSpeed;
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
            Console.WriteLine("4. Average Speed Car");
            Console.WriteLine("5. Average Speed Motorcycle");
            Console.WriteLine("6. Average Speed Bike");
            Console.WriteLine("7. Average Speed Foot");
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
                Console.WriteLine($"Manager ID: {s_dal!.Config.ManagerId}");
                break;
            case "2":
                Console.WriteLine($"Manager Password: {s_dal!.Config.ManagerPassword}");
                break;
            case "3":
                Console.WriteLine($"Max Company Delivery Distance: {s_dal!.Config.MaxCompanyDeliveryDistance}");
                break;
            case "4":
                Console.WriteLine($"Avg Speed Car: {s_dal!.Config.AvgSpeedCar}");
                break;
            case "5":
                Console.WriteLine($"Avg Speed Moto: {s_dal!.Config.AvgSpeedMoto}");
                break;
            case "6":
                Console.WriteLine($"Avg Speed Bike: {s_dal!.Config.AvgSpeedBike}");
                break;
            case "7":
                Console.WriteLine($"Avg Speed Walk: {s_dal!.Config!.AvgSpeedWalk}");
                break;
            case "8":
                Console.WriteLine($"Max Delivery Time: {s_dal!.Config!.MaxDeliveryTime}");
                break;
            case "9":
                Console.WriteLine($"Risk Time: {s_dal!.Config.RiskTime}");
                break;
            case "10":
                Console.WriteLine($"Inactive Time: {s_dal!.Config.InactiveTime}");
                break;
            case "11":
                Console.WriteLine($"Company Address: {s_dal!.Config.CompanyAddress}");
                break;
            case "12":
                Console.WriteLine($"Latitude: {s_dal.Config!.Latitude}");
                break;
            case "13":
                Console.WriteLine($"Longitude: {s_dal.Config!.Longitude}");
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
            s_dal!.Courier.DeleteAll();
            s_dal!.Order.DeleteAll();
            s_dal!.Delivery.DeleteAll();

            // Reset Config variables
            s_dal!.Config.Reset();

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
        return s_dal!.Delivery.ReadAll()
            .Where(delivery => delivery.CourierId == courierId)
            .Any(delivery =>
            {
                DateTime existingStart = delivery.StartDelivery;
                DateTime existingEnd = delivery.EndDelivery ?? DateTime.MaxValue;
                return windowStart < existingEnd && windowEnd > existingStart;
            });
    }
    private static double CalculateDistance(double latitude1, double longtitude1, double latitude2, double longtitude2)
    {
        const double earthRadius = 6371d;
        double dLatitude = DegreesToRadians(latitude2 - latitude1);
        double dLontitude = DegreesToRadians(longtitude2 - longtitude1);

        double a = Math.Sin(dLatitude / 2) * Math.Sin(dLatitude / 2) +
                   Math.Cos(DegreesToRadians(latitude1)) * Math.Cos(DegreesToRadians(latitude2)) *
                   Math.Sin(dLontitude / 2) * Math.Sin(dLontitude / 2);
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
