namespace Hotel.Domain;

public class StandardRoom : Room
{
    public int FloorLevel { get; set; }
    public int BedCount { get; set; }

    public override string Category => "Standard";

    public StandardRoom() : base()
    {
        FloorLevel = 1;
        BedCount = 1;
    }

    public StandardRoom(
        int number,
        string type,
        decimal pricePerNight,
        int days,
        string status,
        string details,
        int floorLevel,
        int bedCount,
        string? occupantFirstName = null,
        string? occupantLastName = null,
        string? occupantId = null,
        int? occupantAge = null)
        : base(number, type, pricePerNight, days, status, details, occupantFirstName, occupantLastName, occupantId, occupantAge)
    {
        FloorLevel = floorLevel > 0 ? floorLevel : 1;
        BedCount = bedCount > 0 ? bedCount : 1;
    }

    public override decimal CalculateExtraCharge()
    {
        return 0m;
    }

    public override string GetFeatures()
    {
        return $"Piso {FloorLevel}, {BedCount} cama(s)";
    }
}
