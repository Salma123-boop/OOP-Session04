using System;

public abstract class Shipment : ITrackable, IInsurable
{
    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;
    private DeliveryAddress _destination;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = value;
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            _description = value;
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than zero.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get => _destination;
        set => _destination = value ?? throw new ArgumentNullException(nameof(Destination));
    }

    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    public abstract string GetTrackingStatus();
    public abstract decimal CalculateInsurance();
}