namespace Hotel.Domain;

public class SuiteRoom : Room
{
    public bool HasJacuzzi { get; set; }
    public bool HasBalcony { get; set; }

    public override string Category => "Suite";

    public SuiteRoom() : base() { }

    public SuiteRoom(int number, string type, decimal pricePerNight, int days, string status, string details, bool hasJacuzzi, bool hasBalcony)
        : base(number, type, pricePerNight, days, status, details)
    {
        HasJacuzzi = hasJacuzzi;
        HasBalcony = hasBalcony;
    }

    public override decimal CalculateExtraCharge() => HasJacuzzi ? Subtotal * 0.10m : 0m;

    public override string GetFeatures()
    {
        string jacuzziText = HasJacuzzi ? "Jacuzzi" : "Sin jacuzzi";
        string balconyText = HasBalcony ? "Balcón" : "Sin balcón";
        return $"{jacuzziText}, {balconyText}";
    }
}