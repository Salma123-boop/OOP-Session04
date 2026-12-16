using System;

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 15m);

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public override string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}