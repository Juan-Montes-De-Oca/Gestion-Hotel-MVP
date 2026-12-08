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

    public StandardRoom(int number, string type, decimal pricePerNight, int days, string status, string details, int floorLevel, int bedCount)
        : base(number, type, pricePerNight, days, status, details)
    {
        FloorLevel = floorLevel;
        BedCount = bedCount;
    }

    public override decimal CalculateExtraCharge() => 0m;

    public override string GetFeatures() => $"Piso {FloorLevel}, {BedCount} cama(s)";
}