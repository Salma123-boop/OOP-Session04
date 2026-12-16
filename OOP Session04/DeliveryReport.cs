using System;

public class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        string label = shipment.GetType().Name switch
        {
            nameof(StandardShipment) => "Standard Shipment Insurance",
            nameof(ExpressShipment) => "Express Shipment Insurance",
            nameof(InternationalShipment) => "International Shipment Insurance",
            _ => "Shipment Insurance"
        };

        Console.WriteLine($"{label}: {shipment.CalculateInsurance():F2} EGP");
    }
}