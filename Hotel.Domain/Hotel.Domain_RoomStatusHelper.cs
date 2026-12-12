using System;

namespace Hotel.Domain;

public static class RoomStatusHelper
{
    public const int MaxOccupantAge = 125;

    public static bool IsValidAge(int? age)
    {
        return !age.HasValue || (age.Value > 0 && age.Value <= MaxOccupantAge);
    }

    public static string ResolveRoomStatus(
        string? occupantFirstName,
        string? occupantLastName,
        string? occupantId,
        string? requestedStatus = null)
    {
        bool hasOccupant = !string.IsNullOrWhiteSpace(occupantFirstName)
                        || !string.IsNullOrWhiteSpace(occupantLastName)
                        || !string.IsNullOrWhiteSpace(occupantId);

        if (hasOccupant)
        {
            return "Ocupada";
        }

        if (!string.IsNullOrWhiteSpace(requestedStatus))
        {
            if (requestedStatus.Equals("Mantenimiento", StringComparison.OrdinalIgnoreCase))
            {
                return "Mantenimiento";
            }

            if (requestedStatus.Equals("Limpieza", StringComparison.OrdinalIgnoreCase))
            {
                return "Limpieza";
            }
        }

        return "Disponible";
    }
}
