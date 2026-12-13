using System;
using System;
using System.Collections.Generic;

// Interfaces
public interface ITrackable
{
    string GetTrackingStatus();
}

public interface IInsurable
{
    decimal CalculateInsurance();
}

// Abstract base class
public abstract class Shipment
{
    public string TrackingCode { get; set; }
    public string Description { get; set; }

    public abstract decimal EstimatedCost { get; }

    protected Shipment(string trackingCode, string description)
    {
        TrackingCode = trackingCode;
        Description = description;
    }

    public abstract void PrintShipment();
}

// Standard shipment
public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public override decimal EstimatedCost => 95m;

    public StandardShipment(string trackingCode, string description)
        : base(trackingCode, description)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description  : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return "is Ready";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

// Express shipment
public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    public decimal ExtraFee { get; set; }

    public override decimal EstimatedCost => 100m;

    public ExpressShipment(string trackingCode, decimal extraFee)
        : base(trackingCode, "Express Shipment")
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Extra Fee    : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return "is Out for Delivery";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}

// International shipment
public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    public string DestinationCountry { get; set; }

    public override decimal EstimatedCost => 260m;

    public InternationalShipment(string trackingCode, string destinationCountry)
        : base(trackingCode, "International Shipment")
    {
        DestinationCountry = destinationCountry;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    public string GetTrackingStatus()
    {
        return "has been Delivered";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}

// Stores and prints shipments
public class DeliveryCenter
{
    private readonly List<Shipment> items = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        items.Add(shipment);
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("========================================");
        Console.WriteLine();

        foreach (Shipment shipment in items)
        {
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (ITrackable item in items)
        {
            DeliveryReport.PrintShipment(item);
        }
    }
}

// Reports use interfaces (interface polymorphism)
public class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        string code = ((Shipment)shipment).TrackingCode;
        Console.WriteLine($"Shipment {code} {shipment.GetTrackingStatus()}.");
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        string name = shipment.GetType().Name;
        decimal insurance = shipment.CalculateInsurance();
        Console.WriteLine($"{name} Insurance: {insurance:F2} EGP");
    }
}

public class Program
{
    public static void Main()
    {
        // Create the three shipment objects
        StandardShipment standard = new StandardShipment("SH001", "Laptop");
        ExpressShipment express = new ExpressShipment("SH002", 30m);
        InternationalShipment international =
            new InternationalShipment("SH003", "Germany");

        // Add all shipments to the delivery center
        DeliveryCenter center = new DeliveryCenter();
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // Print shipment details
        center.PrintAllShipments();

        // Print tracking status of every shipment
        Console.WriteLine("Tracking Status");
        Console.WriteLine();
        ITrackable[] trackableItems = { standard, express, international };

        foreach (ITrackable item in trackableItems)
        {
            DeliveryReport.PrintShipment(item);
        }

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Print insurance cost of every shipment
        Console.WriteLine("Insurance");
        Console.WriteLine();
        IInsurable[] insurableItems = { standard, express, international };

        foreach (IInsurable item in insurableItems)
        {
            DeliveryReport.PrintInsurance(item);
        }

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }
}

namespace assignment_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
        }
    }
}
