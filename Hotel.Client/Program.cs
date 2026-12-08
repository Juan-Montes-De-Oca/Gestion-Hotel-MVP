using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

class Program
{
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
            Console.Write("Elija una opción correspondiente (0 - 5): ");

            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("\nERROR! Opción inválida.");
                Pause();
                continue;
            }

            try
            {
                switch (option)
                {
                    case 1: await RegisterRoomAsync(); break;
                    case 2: await ListRoomsAsync(); break;
                    case 3: await SearchRoomAsync(); break;
                    case 4: await UpdateRoomAsync(); break;
                    case 5: await DeleteRoomAsync(); break;
                    case 0: Console.WriteLine("\n=== HASTA PRONTO! ==="); break;
                    default: Console.WriteLine("\nERROR! Opción fuera de rango."); break;
                }
            }
            catch (HttpRequestException)
            {
                Console.WriteLine("\nERROR! Inicie primero Hotel.Api en http://localhost:5055.");
            }

            if (option != 0) Pause();

        } while (option != 0);
    }

    static async Task RegisterRoomAsync()
    {
        Console.WriteLine("\n=== REGISTRAR NUEVA HABITACIÓN ===");
        Console.Write("Número de habitación (Ej. 101): ");
        int.TryParse(Console.ReadLine(), out int number);

        Console.WriteLine("Tipo: 1. Individual ($40) | 2. Doble ($60) | 3. Matrimonial ($75) | 4. Suite Junior ($120) | 5. Suite Presidencial ($200)");
        int.TryParse(Console.ReadLine(), out int typeOption);

        (string roomType, decimal pricePerNight, bool isSuite) = typeOption switch
        {
            2 => ("Doble", 60m, false),
            3 => ("Matrimonial", 75m, false),
            4 => ("Suite Junior", 120m, true),
            5 => ("Suite Presidencial", 200m, true),
            _ => ("Individual (Single)", 40m, false)
        };

        Console.Write("Cantidad de días: ");
        int.TryParse(Console.ReadLine(), out int days);
        if (days <= 0) days = 1;

        Console.WriteLine("Estado: 1. Disponible | 2. Ocupada | 3. Mantenimiento | 4. Limpieza");
        int.TryParse(Console.ReadLine(), out int statusOption);
        string status = statusOption switch
        {
            2 => "Ocupada",
            3 => "Mantenimiento",
            4 => "Limpieza",
            _ => "Disponible"
        };

        Console.Write("Detalles o ubicación (Ej. Vista al mar): ");
        string details = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(details)) details = "Estándar";

        HttpResponseMessage response;
        if (isSuite)
        {
            Console.Write("¿Tiene jacuzzi? (S/N): ");
            bool hasJacuzzi = ((Console.ReadLine() ?? "").Trim().ToUpper() == "S");
            Console.Write("¿Tiene balcón? (S/N): ");
            bool hasBalcony = ((Console.ReadLine() ?? "").Trim().ToUpper() == "S");

            response = await HttpClient.PostAsJsonAsync("/api/rooms/suite", new
            {
                Number = number,
                Type = roomType,
                PricePerNight = pricePerNight,
                Days = days,
                Status = status,
                Details = details,
                HasJacuzzi = hasJacuzzi,
                HasBalcony = hasBalcony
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
                BedCount = bedCount > 0 ? bedCount : 1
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
        Console.Write("Ingrese número o palabra clave (tipo/estado/detalle): ");
        string input = (Console.ReadLine() ?? "").Trim();

        string url = int.TryParse(input, out int roomNumber)
            ? $"/api/rooms/search?number={roomNumber}"
            : $"/api/rooms/search?keyword={Uri.EscapeDataString(input)}";

        var results = await HttpClient.GetFromJsonAsync<List<string>>(url);
        if (results == null || results.Count == 0)
        {
            Console.WriteLine("No se encontraron habitaciones.");
            return;
        }

        foreach (var line in results) Console.WriteLine(line);
    }

    static async Task UpdateRoomAsync()
    {
        Console.WriteLine("\n=== MODIFICAR HABITACIÓN ===");
        Console.Write("Número de habitación: ");
        if (!int.TryParse(Console.ReadLine(), out int number)) return;

        Console.Write("Nuevo precio por noche (Enter para mantener actual): ");
        string priceText = (Console.ReadLine() ?? "").Trim();
        decimal? newPrice = decimal.TryParse(priceText, out decimal parsedPrice) ? parsedPrice : null;

        Console.Write("Nuevos días (Enter para mantener actual): ");
        string daysText = (Console.ReadLine() ?? "").Trim();
        int? newDays = int.TryParse(daysText, out int parsedDays) ? parsedDays : null;

        Console.WriteLine("Nuevo estado: 1. Disponible | 2. Ocupada | 3. Mantenimiento | 4. Limpieza");
        int.TryParse(Console.ReadLine(), out int statusOption);
        string status = statusOption switch
        {
            2 => "Ocupada",
            3 => "Mantenimiento",
            4 => "Limpieza",
            _ => "Disponible"
        };

        var response = await HttpClient.PutAsJsonAsync($"/api/rooms/{number}", new
        {
            PricePerNight = newPrice,
            Days = newDays,
            Status = status
        });

        string message = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"\n{message.Trim('"')}");
    }

    static async Task DeleteRoomAsync()
    {
        Console.WriteLine("\n=== ELIMINAR HABITACIÓN ===");
        Console.Write("Número de habitación a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int number)) return;

        var response = await HttpClient.DeleteAsync($"/api/rooms/{number}");
        string message = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"\n{message.Trim('"')}");
    }

    static void Pause()
    {
        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private record RoomItem(string DisplayLine);
}