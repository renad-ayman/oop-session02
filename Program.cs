//------------------------ Part 01 : Theoretical Questions ------------------------

//------------------------ Question 1 ------------------------

//a) What is the difference between a class and a struct? 
//Answer: A class is a reference type, while a struct is a value type.
//This means that when you create an instance of a class, it is allocated on the heap and accessed via a reference, whereas an instance of a struct is allocated on the stack and contains the actual data. Additionally, classes support inheritance and polymorphism, while structs do not.  

//b) Why are classes more suitable than structs for large applications? 
//Answer: Classes are more suitable for large applications because they provide features such as inheritance, polymorphism, and encapsulation, which allow for better code organization and reusability. Additionally, classes can be easily extended and modified without affecting existing code, making them more flexible for complex applications.
//Structs, on the other hand, are limited in their capabilities and are better suited for small, lightweight data structures.

//------------------------ Question 2 ------------------------

//a) Which class is the parent class? 
//Answer: Shipment is the parent class, as it is the base class from which other classes inherit properties and methods.

//b) Which class is the child class? 
//Answer: ExpressShipment is the child class, as it inherits from the Shipment class and extends its functionality.

//c) What members are inherited by ExpressShipment? 
//Answer: ExpressShipment inherits the Trackingcode property from the Shipment class, as well as any methods defined in the Shipment class.

//d) Why is inheritance better than duplicating the same code in multiple classes? 
//Answer: Inheritance is better than duplicating the same code in multiple classes because it promotes code reusability and maintainability. By defining common functionality in a base class, child classes can inherit that functionality without having to rewrite it.
//This reduces code duplication, minimizes the risk of errors, and makes it easier to update or modify the shared behavior in one place rather than in multiple locations.

//------------------------ Part 02 : Practical ------------------------

using System;
//Question 1
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

//Question 2
public class Shipment
{
    private string trackingCode = "";
    private string description = "Unknown";
    private decimal weight = 1;
    private decimal deliveryFee = 50;

    public string TrackingCode
    {
        get { return trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    //Question 3: Constructor Overloading
    public Shipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty or null.");
        }

        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty or null.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty or null.");
        }

        if (weight <= 0)
        {
            throw new ArgumentException("Weight must be greater than zero.");
        }

        if (deliveryFee <= 0)
        {
            throw new ArgumentException("Delivery fee must be greater than zero.");
        }

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    //Question 4
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " KG");
        Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

//Question 3: StandardShipment
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}

//Question 4: ExpressShipment
public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value >= 0)
            {
                extraFee = value;
            }
        }
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
        {
            throw new ArgumentException("Extra fee cannot be negative.");
        }

        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.PrintShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
    }
}

//Question 5: InternationalShipment
public class InternationalShipment : Shipment
{
    private string destinationCountry = "Unknown";
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                destinationCountry = value;
            }
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
            {
                customsFee = value;
            }
        }
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public InternationalShipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee, DeliveryAddress destination,
        string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            throw new ArgumentException("Destination country cannot be empty.");
        }

        if (customsFee < 0)
        {
            throw new ArgumentException("Customs fee cannot be negative.");
        }

        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.PrintShipment();
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
    }
}

//Question 6: DeliveryCenter
public class DeliveryCenter
{
    private Shipment?[] shipments = new Shipment?[20];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    //Integer Indexer
    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }

            return null;
        }

        set
        {
            if (index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    //String Indexer
    public Shipment? this[string trackingCode]
    {
        get
        {
            foreach (var shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }

    //Add Shipment
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            return false;
        }

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    //Remove Shipment
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < shipments.Length - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[shipments.Length - 1] = null;

                return true;
            }
        }

        return false;
    }

    //Print All Shipments
    public void PrintAllShipments()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("Delivery Center: " + CenterName);
        Console.WriteLine("================================");

        foreach (var shipment in shipments)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine("-------------------------------");
            }
        }
    }
}

//Main Program
class Program
{
    static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string value = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Invalid input. Please enter text.");
        }
    }

    static decimal ReadPositiveDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out decimal value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a number greater than zero.");
        }
    }

    static decimal ReadNonNegativeDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out decimal value)
                && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Enter zero or a positive number.");
        }
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");

        int buildingNumber;

        while (true)
        {
            Console.Write("Building Number: ");

            if (int.TryParse(Console.ReadLine(), out buildingNumber) && buildingNumber >= 0)
            {
                break;
            }

            Console.WriteLine("Invalid building number.");
        }

        return new DeliveryAddress(city, street, buildingNumber);
    }

    static void Main(string[] args)
    {
        //Question 1: Create DeliveryCenter

        string centerName = ReadText("Enter Delivery Center Name: ");

        DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);

        //Question 2: Create StandardShipment

        Console.WriteLine("\n--- Standard Shipment ---");

        string code1 = ReadText("Tracking Code: ");
        string description1 = ReadText("Description: ");
        decimal weight1 = ReadPositiveDecimal("Weight: ");
        decimal fee1 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address1 = ReadAddress();

        StandardShipment standard = new StandardShipment(code1, description1, weight1, fee1, address1);

        deliveryCenter.AddShipment(standard);

        //Question 3: Create ExpressShipment

        Console.WriteLine("\n--- Express Shipment ---");

        string code2 = ReadText("Tracking Code: ");
        string description2 = ReadText("Description: ");
        decimal weight2 = ReadPositiveDecimal("Weight: ");
        decimal fee2 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address2 = ReadAddress();
        decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

        ExpressShipment express = new ExpressShipment(code2, description2, weight2, fee2, address2, extraFee);

        deliveryCenter.AddShipment(express);

        //Question 4: Create InternationalShipment

        Console.WriteLine("\n--- International Shipment ---");

        string code3 = ReadText("Tracking Code: ");
        string description3 = ReadText("Description: ");
        decimal weight3 = ReadPositiveDecimal("Weight: ");
        decimal fee3 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address3 = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

        InternationalShipment international = new InternationalShipment(
            code3, description3, weight3, fee3,
            address3, country, customsFee);

        deliveryCenter.AddShipment(international);

        //Question 5: Print All Shipments

        deliveryCenter.PrintAllShipments();

        //Question 6: Search Shipment

        Console.Write("\nEnter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? "";

        Shipment? found = deliveryCenter[searchCode];

        if (found != null)
        {
            Console.WriteLine("\nShipment found: " + found.TrackingCode + " - " + found.Description);
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        //Question 7: Remove Shipment

        Console.Write("\nEnter a tracking code to remove: ");
        string removeCode = Console.ReadLine() ?? "";

        if (deliveryCenter.RemoveShipment(removeCode))
        {
            Console.WriteLine("Shipment removed successfully.");
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        //Question 8: Print Remaining Shipments

        Console.WriteLine("\n--- Remaining Shipments ---");

        deliveryCenter.PrintAllShipments();
    }
}