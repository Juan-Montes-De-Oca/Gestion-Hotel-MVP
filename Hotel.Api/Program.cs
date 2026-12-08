using System;
using System.Linq;
using Hotel.Application;
using Hotel.Data;
using Hotel.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

string connectionString = "Server=JUAN\\SQLEXPRESS;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddSingleton(new RoomRepository(connectionString));
builder.Services.AddSingleton<RoomService>();

var app = builder.Build();

app.MapGet("/api/rooms", (RoomService service) =>
{
    var response = service.GetAllRooms().Select(r => new RoomDto(
        r.Id,
        r.Number,
        r.Category,
        r.Type,
        r.PricePerNight,
        r.Days,
        r.CalculateTotal(),
        r.Status,
        r.Details,
        r.FormatDisplayLine()
    ));
    return Results.Ok(response);
});

app.MapGet("/api/rooms/search", (int? number, string? keyword, RoomService service) =>
{
    if (number.HasValue)
    {
        var room = service.Search(number.Value);
        return room != null ? Results.Ok(new[] { room.FormatDisplayLine() }) : Results.Ok(Array.Empty<string>());
    }

    var matches = service.Search(keyword ?? string.Empty).Select(r => r.FormatDisplayLine());
    return Results.Ok(matches);
});

app.MapPost("/api/rooms/standard", (CreateStandardRoomDto dto, RoomService service) =>
{
    var room = new StandardRoom(dto.Number, dto.Type, dto.PricePerNight, dto.Days, dto.Status, dto.Details, dto.FloorLevel, dto.BedCount);
    var result = service.RegisterRoom(room);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

app.MapPost("/api/rooms/suite", (CreateSuiteRoomDto dto, RoomService service) =>
{
    var room = new SuiteRoom(dto.Number, dto.Type, dto.PricePerNight, dto.Days, dto.Status, dto.Details, dto.HasJacuzzi, dto.HasBalcony);
    var result = service.RegisterRoom(room);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

app.MapPut("/api/rooms/{number}", (int number, UpdateRoomDto dto, RoomService service) =>
{
    var result = dto.PricePerNight.HasValue && dto.Days.HasValue
        ? service.UpdateRoom(number, dto.PricePerNight.Value, dto.Days.Value, dto.Status)
        : service.UpdateRoom(number, dto.Status);

    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

app.MapDelete("/api/rooms/{number}", (int number, RoomService service) =>
{
    var result = service.DeleteRoom(number);
    return result.Success ? Results.Ok(result.Message) : Results.BadRequest(result.Message);
});

app.Run("http://localhost:5055");

public record RoomDto(int Id, int Number, string Category, string Type, decimal PricePerNight, int Days, decimal Total, string Status, string Details, string DisplayLine);
public record CreateStandardRoomDto(int Number, string Type, decimal PricePerNight, int Days, string Status, string Details, int FloorLevel, int BedCount);
public record CreateSuiteRoomDto(int Number, string Type, decimal PricePerNight, int Days, string Status, string Details, bool HasJacuzzi, bool HasBalcony);
public record UpdateRoomDto(decimal? PricePerNight, int? Days, string Status);