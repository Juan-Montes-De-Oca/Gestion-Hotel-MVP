using System;
using System.Collections.Generic;
using System.Linq;
using Hotel.Application;
using Hotel.Data;
using Hotel.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios y conexión a SQL Server
string connectionString = "Server=JUAN\\SQLEXPRESS;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddSingleton(new RoomRepository(connectionString));
builder.Services.AddSingleton<RoomService>();

var app = builder.Build();

// Listar todas las habitaciones
app.MapGet("/api/rooms", (RoomService service) =>
{
    var rooms = service.GetAllRooms();
    var response = new List<RoomDto>();

    foreach (var room in rooms)
    {
        int? floorLevel = null;
        int? bedCount = null;
        bool? hasJacuzzi = null;
        bool? hasBalcony = null;

        if (room is StandardRoom standard)
        {
            floorLevel = standard.FloorLevel;
            bedCount = standard.BedCount;
        }
        else if (room is SuiteRoom suite)
        {
            hasJacuzzi = suite.HasJacuzzi;
            hasBalcony = suite.HasBalcony;
        }

        response.Add(new RoomDto
        {
            Id = room.Id,
            Number = room.Number,
            Category = room.Category,
            Type = room.Type,
            PricePerNight = room.PricePerNight,
            Days = room.Days,
            Total = room.CalculateTotal(),
            Status = room.Status,
            Details = room.Details,
            Features = room.GetFeatures(),
            DisplayLine = room.FormatDisplayLine(),
            FloorLevel = floorLevel,
            BedCount = bedCount,
            HasJacuzzi = hasJacuzzi,
            HasBalcony = hasBalcony,
            OccupantFirstName = room.OccupantFirstName,
            OccupantLastName = room.OccupantLastName,
            OccupantId = room.OccupantId,
            OccupantAge = room.OccupantAge
        });
    }

    return Results.Ok(response);
});

// Buscar por número o palabra clave
app.MapGet("/api/rooms/search", (int? number, string? keyword, RoomService service) =>
{
    if (number.HasValue)
    {
        var room = service.Search(number.Value);
        if (room != null)
        {
            return Results.Ok(new[] { room.FormatDisplayLine() });
        }

        return Results.Ok(Array.Empty<string>());
    }

    var matches = service.Search(keyword ?? string.Empty).Select(r => r.FormatDisplayLine());
    return Results.Ok(matches);
});

// Registrar habitación estándar
app.MapPost("/api/rooms/standard", (CreateStandardRoomDto dto, RoomService service) =>
{
    var room = new StandardRoom(
        dto.Number,
        dto.Type,
        dto.PricePerNight,
        dto.Days,
        dto.Status,
        dto.Details,
        dto.FloorLevel,
        dto.BedCount,
        dto.OccupantFirstName,
        dto.OccupantLastName,
        dto.OccupantId,
        dto.OccupantAge);

    var result = service.RegisterRoom(room);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

// Registrar suite
app.MapPost("/api/rooms/suite", (CreateSuiteRoomDto dto, RoomService service) =>
{
    var room = new SuiteRoom(
        dto.Number,
        dto.Type,
        dto.PricePerNight,
        dto.Days,
        dto.Status,
        dto.Details,
        dto.HasJacuzzi,
        dto.HasBalcony,
        dto.OccupantFirstName,
        dto.OccupantLastName,
        dto.OccupantId,
        dto.OccupantAge);

    var result = service.RegisterRoom(room);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

// Modificar habitación
app.MapPut("/api/rooms/{number}", (int number, UpdateRoomDto dto, RoomService service) =>
{
    var result = service.UpdateRoom(
        number,
        dto.PricePerNight,
        dto.Days,
        dto.Status,
        dto.OccupantFirstName,
        dto.OccupantLastName,
        dto.OccupantId,
        dto.OccupantAge);

    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

// Eliminar habitación
app.MapDelete("/api/rooms/{number}", (int number, RoomService service) =>
{
    var result = service.DeleteRoom(number);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

app.Run("http://localhost:5055");

// DTOs de la API
public class RoomDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int Days { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Features { get; set; } = string.Empty;
    public string DisplayLine { get; set; } = string.Empty;
    public int? FloorLevel { get; set; }
    public int? BedCount { get; set; }
    public bool? HasJacuzzi { get; set; }
    public bool? HasBalcony { get; set; }
    public string? OccupantFirstName { get; set; }
    public string? OccupantLastName { get; set; }
    public string? OccupantId { get; set; }
    public int? OccupantAge { get; set; }
}

public class CreateStandardRoomDto
{
    public int Number { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int Days { get; set; }
    public string Status { get; set; } = "Disponible";
    public string Details { get; set; } = "Estándar";
    public int FloorLevel { get; set; } = 1;
    public int BedCount { get; set; } = 1;
    public string? OccupantFirstName { get; set; }
    public string? OccupantLastName { get; set; }
    public string? OccupantId { get; set; }
    public int? OccupantAge { get; set; }
}

public class CreateSuiteRoomDto
{
    public int Number { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int Days { get; set; }
    public string Status { get; set; } = "Disponible";
    public string Details { get; set; } = "Estándar";
    public bool HasJacuzzi { get; set; }
    public bool HasBalcony { get; set; }
    public string? OccupantFirstName { get; set; }
    public string? OccupantLastName { get; set; }
    public string? OccupantId { get; set; }
    public int? OccupantAge { get; set; }
}

public class UpdateRoomDto
{
    public decimal? PricePerNight { get; set; }
    public int? Days { get; set; }
    public string? Status { get; set; }
    public string? OccupantFirstName { get; set; }
    public string? OccupantLastName { get; set; }
    public string? OccupantId { get; set; }
    public int? OccupantAge { get; set; }
}
