using System;
using System.Collections.Generic;

public class DeliveryCenter
{
    private List<Shipment> _shipments = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        if (shipment != null)
            _shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==================================================");
        foreach (var shipment in _shipments)
        {
            shipment.PrintShipment();
        }
    }

    public void PrintTrackingStatuses()
    {
        Console.WriteLine("Tracking Status");
        Console.WriteLine("--------------------------------------------------");
        foreach (ITrackable t in _shipments)
        {
            Console.WriteLine(t.GetTrackingStatus());
        }
        Console.WriteLine("--------------------------------------------------");
    }

    public void PrintInsurances()
    {
        Console.WriteLine("Insurance");
        Console.WriteLine("--------------------------------------------------");
        foreach (IInsurable i in _shipments)
        {
            DeliveryReport.PrintInsurance(i);
        }
        Console.WriteLine("--------------------------------------------------");
    }
}