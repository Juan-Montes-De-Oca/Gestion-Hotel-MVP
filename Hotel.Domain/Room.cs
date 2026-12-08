using System;

namespace Hotel.Domain;

public abstract class Room
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Type { get; set; }
    public decimal PricePerNight { get; set; }
    public int Days { get; set; }
    public string Status { get; set; }
    public string Details { get; set; }

    public abstract string Category { get; }

    public decimal Subtotal => PricePerNight * (Days > 0 ? Days : 1);

    protected Room()
    {
        Type = string.Empty;
        Status = "Disponible";
        Details = "Estándar";
        Days = 1;
    }

    protected Room(int number, string type, decimal pricePerNight, int days, string status, string details)
    {
        Number = number;
        Type = type;
        PricePerNight = pricePerNight;
        Days = days > 0 ? days : 1;
        Status = status;
        Details = string.IsNullOrWhiteSpace(details) ? "Estándar" : details;
    }

    public abstract decimal CalculateExtraCharge();
    public abstract string GetFeatures();

    public decimal CalculateTotal() => Subtotal + CalculateExtraCharge();

    public bool Matches(int roomNumber) => Number == roomNumber;

    public bool Matches(string keyword)
    {
        return Type.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
               Status.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
               Details.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    public virtual string FormatDisplayLine()
    {
        return $"N.º: {Number} | Tipo: {Type} | Precio/Noche: ${PricePerNight:F2} | Días: {Days} | Total: ${CalculateTotal():F2} | Estado: {Status} | Detalle: {Details} ({GetFeatures()})";
    }
}