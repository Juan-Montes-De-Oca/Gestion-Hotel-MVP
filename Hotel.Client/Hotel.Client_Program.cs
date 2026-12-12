using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
    private const int MaxOccupantAge = 125;

    private static readonly HttpClient HttpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5055")
    };

    static async Task Main()
    {
        int option;
        do
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("   SISTEMA DE GESTIÓN DE HABITACIONES DE HOTEL    ");
            Console.WriteLine("==================================================");
            Console.WriteLine("1. Registrar nueva habitación");
            Console.WriteLine("2. Listar todas las habitaciones");
            Console.WriteLine("3. Buscar habitación");
            Console.WriteLine("4. Modificar habitación");
            Console.WriteLine("5. Eliminar habitación");
            Console.WriteLine("0. Salir del programa");
            Console.WriteLine("==================================================");
            Console.Write("Seleccione una opción (0 - 5): ");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("\nError: opción inválida.");
                Pause();
                continue;
            }

            try
            {
                switch (option)
                {
                    case 1:
                        await RegisterRoomAsync();
                        break;
                    case 2:
                        await ListRoomsAsync();
                        break;
                    case 3:
                        await SearchRoomAsync();
                        break;
                    case 4:
                        await UpdateRoomAsync();
                        break;
                    case 5:
                        await DeleteRoomAsync();
                        break;
                    case 0:
                        Console.WriteLine("\nSaliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("\nError: opción fuera de rango.");
                        break;
                }
            }
            catch (HttpRequestException)
            {
                Console.WriteLine("\nError: no se pudo conectar con Hotel.Api en http://localhost:5055.");
            }

            if (option != 0)
            {
                Pause();
            }
        } while (option != 0);
    }

    static async Task RegisterRoomAsync()
    {
        Console.WriteLine("\n=== REGISTRAR NUEVA HABITACIÓN ===");
        Console.Write("Número de habitación (Ej. 101): ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
        {
            Console.WriteLine("Error: el número de habitación debe ser mayor a 0.");
            return;
        }

        Console.WriteLine("Tipo: 1. Individual ($40) | 2. Doble ($60) | 3. Matrimonial ($75) | 4. Suite Junior ($120) | 5. Suite Presidencial ($200)");
        int.TryParse(Console.ReadLine(), out int typeOption);

        string roomType = "Individual (Single)";
        decimal pricePerNight = 40m;
        bool isSuite = false;

        switch (typeOption)
        {
            case 2:
                roomType = "Doble";
                pricePerNight = 60m;
                break;
            case 3:
                roomType = "Matrimonial";
                pricePerNight = 75m;
                break;
            case 4:
                roomType = "Suite Junior";
                pricePerNight = 120m;
                isSuite = true;
                break;
            case 5:
                roomType = "Suite Presidencial";
                pricePerNight = 200m;
                isSuite = true;
                break;
        }

        Console.Write("Cantidad de días: ");
        int.TryParse(Console.ReadLine(), out int days);
        if (days <= 0)
        {
            days = 1;
        }

        Console.Write("Detalles o ubicación (Ej. Vista al mar): ");
        string details = (Console.ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(details))
        {
            details = "Estándar";
        }

        ReadOptionalOccupant(out string? firstName, out string? lastName, out string? occupantId, out int? occupantAge);
        bool hasOccupant = firstName != null || lastName != null || occupantId != null;

        string status = hasOccupant ? "Ocupada" : ReadStatusOption();

        HttpResponseMessage response;
        if (isSuite)
        {
            Console.Write("¿Tiene jacuzzi? (S/N): ");
            bool hasJacuzzi = (Console.ReadLine() ?? string.Empty).Trim().Equals("S", StringComparison.OrdinalIgnoreCase);
            Console.Write("¿Tiene balcón? (S/N): ");
            bool hasBalcony = (Console.ReadLine() ?? string.Empty).Trim().Equals("S", StringComparison.OrdinalIgnoreCase);

            response = await HttpClient.PostAsJsonAsync("/api/rooms/suite", new
            {
                Number = number,
                Type = roomType,
                PricePerNight = pricePerNight,
                Days = days,
                Status = status,
                Details = details,
                HasJacuzzi = hasJacuzzi,
                HasBalcony = hasBalcony,
                OccupantFirstName = firstName,
                OccupantLastName = lastName,
                OccupantId = occupantId,
                OccupantAge = occupantAge
            });
        }
        else
        {
            Console.Write("Piso: ");
            int.TryParse(Console.ReadLine(), out int floorLevel);
            Console.Write("Cantidad de camas: ");
            int.TryParse(Console.ReadLine(), out int bedCount);

            response = await HttpClient.PostAsJsonAsync("/api/rooms/standard", new
            {
                Number = number,
                Type = roomType,
                PricePerNight = pricePerNight,
                Days = days,
                Status = status,
                Details = details,
                FloorLevel = floorLevel > 0 ? floorLevel : 1,
                BedCount = bedCount > 0 ? bedCount : 1,
                OccupantFirstName = firstName,
                OccupantLastName = lastName,
                OccupantId = occupantId,
                OccupantAge = occupantAge
            });
        }

        string message = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"\n{message.Trim('"')}");
    }

    static async Task ListRoomsAsync()
    {
        Console.WriteLine("\n=== LISTADO GENERAL DE HABITACIONES ===");
        var rooms = await HttpClient.GetFromJsonAsync<List<RoomItem>>("/api/rooms");

        if (rooms == null || rooms.Count == 0)
        {
            Console.WriteLine("No hay habitaciones registradas.");
            return;
        }

        for (int i = 0; i < rooms.Count; i++)
        {
            Console.WriteLine($"[{i + 1}] {rooms[i].DisplayLine}");
        }

        Console.WriteLine($"\nTotal de habitaciones: {rooms.Count}");
    }

    static async Task SearchRoomAsync()
    {
        Console.WriteLine("\n=== BUSCAR HABITACIÓN ===");
        Console.Write("Ingrese número o palabra clave (tipo/estado/huésped/detalle): ");
        string input = (Console.ReadLine() ?? string.Empty).Trim();

        string url = int.TryParse(input, out int roomNumber)
            ? $"/api/rooms/search?number={roomNumber}"
            : $"/api/rooms/search?keyword={Uri.EscapeDataString(input)}";

        var results = await HttpClient.GetFromJsonAsync<List<string>>(url);
        if (results == null || results.Count == 0)
        {
            Console.WriteLine("No se encontraron habitaciones.");
            return;
        }

        foreach (string line in results)
        {
            Console.WriteLine(line);
        }
    }

    static async Task UpdateRoomAsync()
    {
        Console.WriteLine("\n=== MODIFICAR HABITACIÓN ===");
        Console.Write("Número de habitación: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
        {
            Console.WriteLine("Error: número de habitación inválido.");
            return;
        }

        Console.Write("Nuevo precio por noche (Enter para mantener actual): ");
        string priceText = (Console.ReadLine() ?? string.Empty).Trim();
        decimal? newPrice = decimal.TryParse(priceText, out decimal parsedPrice) && parsedPrice > 0 ? parsedPrice : null;

        Console.Write("Nuevos días (Enter para mantener actual): ");
        string daysText = (Console.ReadLine() ?? string.Empty).Trim();
        int? newDays = int.TryParse(daysText, out int parsedDays) && parsedDays > 0 ? parsedDays : null;

        ReadOptionalOccupant(out string? firstName, out string? lastName, out string? occupantId, out int? occupantAge);
        bool hasOccupant = firstName != null || lastName != null || occupantId != null;

        string status = hasOccupant ? "Ocupada" : ReadStatusOption();

        var response = await HttpClient.PutAsJsonAsync($"/api/rooms/{number}", new
        {
            PricePerNight = newPrice,
            Days = newDays,
            Status = status,
            OccupantFirstName = firstName,
            OccupantLastName = lastName,
            OccupantId = occupantId,
            OccupantAge = occupantAge
        });

        string message = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"\n{message.Trim('"')}");
    }

    static async Task DeleteRoomAsync()
    {
        Console.WriteLine("\n=== ELIMINAR HABITACIÓN ===");
        Console.Write("Número de habitación a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
        {
            Console.WriteLine("Error: número de habitación inválido.");
            return;
        }

        Console.Write($"¿Seguro que desea eliminar la habitación #{number}? (S/N): ");
        string confirm = (Console.ReadLine() ?? string.Empty).Trim();
        if (!confirm.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Operación cancelada.");
            return;
        }

        var response = await HttpClient.DeleteAsync($"/api/rooms/{number}");
        string message = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"\n{message.Trim('"')}");
    }

    static void ReadOptionalOccupant(out string? firstName, out string? lastName, out string? occupantId, out int? occupantAge)
    {
        firstName = null;
        lastName = null;
        occupantId = null;
        occupantAge = null;

        Console.Write("¿Desea asignar un huésped? (S/N): ");
        string answer = (Console.ReadLine() ?? string.Empty).Trim();
        if (!answer.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Console.Write("Nombre del huésped: ");
        string rawFirst = (Console.ReadLine() ?? string.Empty).Trim();
        firstName = string.IsNullOrWhiteSpace(rawFirst) ? null : rawFirst;

        Console.Write("Apellido del huésped: ");
        string rawLast = (Console.ReadLine() ?? string.Empty).Trim();
        lastName = string.IsNullOrWhiteSpace(rawLast) ? null : rawLast;

        Console.Write("ID / Cédula del huésped: ");
        string rawId = (Console.ReadLine() ?? string.Empty).Trim();
        occupantId = string.IsNullOrWhiteSpace(rawId) ? null : rawId;

        Console.Write("Edad del huésped (opcional): ");
        string rawAge = (Console.ReadLine() ?? string.Empty).Trim();
        if (int.TryParse(rawAge, out int parsedAge) && parsedAge > 0 && parsedAge <= MaxOccupantAge)
        {
            occupantAge = parsedAge;
        }
    }

    static string ReadStatusOption()
    {
        Console.WriteLine("Estado: 1. Disponible | 2. Mantenimiento | 3. Limpieza");
        int.TryParse(Console.ReadLine(), out int statusOption);

        switch (statusOption)
        {
            case 2:
                return "Mantenimiento";
            case 3:
                return "Limpieza";
            default:
                return "Disponible";
        }
    }

    static void Pause()
    {
        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private class RoomItem
    {
        public string DisplayLine { get; set; } = string.Empty;
    }
}
