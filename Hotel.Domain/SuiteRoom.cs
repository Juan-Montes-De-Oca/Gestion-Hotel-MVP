namespace Hotel.Domain;

public class SuiteRoom : Room
{
    public bool HasJacuzzi { get; set; }
    public bool HasBalcony { get; set; }

    public override string Category => "Suite";

    public SuiteRoom() : base()
    {
    }

    public SuiteRoom(
        int number,
        string type,
        decimal pricePerNight,
        int days,
        string status,
        string details,
        bool hasJacuzzi,
        bool hasBalcony,
        string? occupantFirstName = null,
        string? occupantLastName = null,
        string? occupantId = null,
        int? occupantAge = null)
        : base(number, type, pricePerNight, days, status, details, occupantFirstName, occupantLastName, occupantId, occupantAge)
    {
        HasJacuzzi = hasJacuzzi;
        HasBalcony = hasBalcony;
    }

    public override decimal CalculateExtraCharge()
    {
        if (HasJacuzzi)
        {
            return Subtotal * 0.10m;
        }

        return 0m;
    }

    public override string GetFeatures()
    {
        string jacuzziText = HasJacuzzi ? "Jacuzzi" : "Sin jacuzzi";
        string balconyText = HasBalcony ? "Balcón" : "Sin balcón";
        return $"{jacuzziText}, {balconyText}";
    }
}
