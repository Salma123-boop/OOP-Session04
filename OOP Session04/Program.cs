using System;

class Program
{
    static void Main()
    {
        StandardShipment s1 = new StandardShipment(
            "SH001",
            "Laptop",
            3m,
            50m,
            new DeliveryAddress("10 Tahrir St", "Cairo", "Egypt")
        );

        ExpressShipment s2 = new ExpressShipment(
            "SH002",
            "Documents",
            2m,
            50m,
            new DeliveryAddress("25 Fouad St", "Alexandria", "Egypt"),
            30m
        );

        InternationalShipment s3 = new InternationalShipment(
            "SH003",
            "Electronics",
            4m,
            100m,
            new DeliveryAddress("12 Main St", "Berlin", "Germany"),
            60m
        );

        DeliveryCenter center = new DeliveryCenter();
        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        center.PrintAllShipments();
        center.PrintTrackingStatuses();
        center.PrintInsurances();

        ITrackable[] trackableItems = { s1, s2, s3 };
        foreach (ITrackable t in trackableItems)
        {
            DeliveryReport.PrintShipment(t);
        }

        Console.WriteLine();

        IInsurable[] insurableItems = { s1, s2, s3 };
        foreach (IInsurable i in insurableItems)
        {
            DeliveryReport.PrintInsurance(i);
        }

        Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
    }
}