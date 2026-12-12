using System;

namespace Hotel.Domain;

public abstract class Room
{
    // Propiedades de la habitación
    public int Id { get; set; }
    public int Number { get; set; }
    public string Type { get; set; }
    public decimal PricePerNight { get; set; }
    public int Days { get; set; }
    public string Status { get; set; }
    public string Details { get; set; }

    // Propiedades del huésped
    public string? OccupantFirstName { get; set; }
    public string? OccupantLastName { get; set; }
    public string? OccupantId { get; set; }
    public int? OccupantAge { get; set; }

    public abstract string Category { get; }

    public decimal Subtotal
    {
        get
        {
            int validDays = Days > 0 ? Days : 1;
            return PricePerNight * validDays;
        }
    }

    // Constructores
    protected Room()
    {
        Type = string.Empty;
        Status = "Disponible";
        Details = "Estándar";
        Days = 1;
    }

    protected Room(
        int number,
        string type,
        decimal pricePerNight,
        int days,
        string status,
        string details,
        string? occupantFirstName = null,
        string? occupantLastName = null,
        string? occupantId = null,
        int? occupantAge = null)
    {
        Number = number;
        Type = type;
        PricePerNight = pricePerNight;
        Days = days > 0 ? days : 1;
        Details = string.IsNullOrWhiteSpace(details) ? "Estándar" : details.Trim();

        OccupantFirstName = string.IsNullOrWhiteSpace(occupantFirstName) ? null : occupantFirstName.Trim();
        OccupantLastName = string.IsNullOrWhiteSpace(occupantLastName) ? null : occupantLastName.Trim();
        OccupantId = string.IsNullOrWhiteSpace(occupantId) ? null : occupantId.Trim();
        OccupantAge = occupantAge;

        Status = RoomStatusHelper.ResolveRoomStatus(OccupantFirstName, OccupantLastName, OccupantId, status);
    }

    // Métodos polimórficos
    public abstract decimal CalculateExtraCharge();
    public abstract string GetFeatures();

    public decimal CalculateTotal()
    {
        return Subtotal + CalculateExtraCharge();
    }

    // Sobrecarga de búsqueda
    public bool Matches(int roomNumber)
    {
        return Number == roomNumber;
    }

    public bool Matches(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return true;
        }

        return Number.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Category.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Type.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Status.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || Details.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || (OccupantFirstName != null && OccupantFirstName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            || (OccupantLastName != null && OccupantLastName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            || (OccupantId != null && OccupantId.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    public virtual string FormatDisplayLine()
    {
        string occupantText = "Sin asignar";
        string fullName = $"{OccupantFirstName} {OccupantLastName}".Trim();

        if (!string.IsNullOrWhiteSpace(fullName) || !string.IsNullOrWhiteSpace(OccupantId))
        {
            string displayName = string.IsNullOrWhiteSpace(fullName) ? "Huésped" : fullName;
            string idText = string.IsNullOrWhiteSpace(OccupantId) ? "" : $" | ID: {OccupantId}";
            occupantText = $"{displayName}{idText}";
        }

        return $"N.º: {Number} | Tipo: {Type} | Precio/Noche: ${PricePerNight:F2} | Días: {Days} | Total: ${CalculateTotal():F2} | Estado: {Status} | Huésped: {occupantText} | Detalle: {Details} | {GetFeatures()}";
    }
}
