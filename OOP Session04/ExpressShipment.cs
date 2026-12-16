using System;

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 10m) + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public override string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Out for Delivery.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}