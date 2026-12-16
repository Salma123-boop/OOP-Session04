using System;

public class InternationalShipment : Shipment
{
    public decimal CustomsDuty { get; set; }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsDuty)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CustomsDuty = customsDuty;
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 25m) + CustomsDuty;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code      : {TrackingCode}");
        Console.WriteLine($"Destination Country: {Destination.Country}");
        Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        Console.WriteLine("--------------------------------------------------");
    }

    public override string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}