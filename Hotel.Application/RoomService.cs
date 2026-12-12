using System;
using System.Collections.Generic;
using System.Linq;
using Hotel.Data;
using Hotel.Domain;

namespace Hotel.Application;

public class RoomService
{
    private readonly RoomRepository _repository;
    private List<Room>? _roomsCache;
    private DateTime _lastCacheUpdate;
    private readonly TimeSpan _cacheTtl = TimeSpan.FromSeconds(30);

    public RoomService(RoomRepository repository)
    {
        _repository = repository;
    }

    // Consultas
    public List<Room> GetAllRooms()
    {
        if (_roomsCache != null && (DateTime.Now - _lastCacheUpdate) < _cacheTtl)
        {
            return _roomsCache;
        }

        _roomsCache = _repository.GetAll();
        _lastCacheUpdate = DateTime.Now;
        return _roomsCache;
    }

    public Room? Search(int roomNumber)
    {
        return GetAllRooms().FirstOrDefault(r => r.Matches(roomNumber));
    }

    public List<Room> Search(string keyword)
    {
        return GetAllRooms().Where(r => r.Matches(keyword)).ToList();
    }

    // Registro
    public (bool Success, string Message) RegisterRoom(Room room)
    {
        if (room.Number <= 0)
        {
            return (false, "El número de habitación debe ser mayor a 0.");
        }

        if (room.PricePerNight <= 0)
        {
            return (false, "La tarifa por noche debe ser mayor a 0.");
        }

        if (room.Days <= 0)
        {
            return (false, "La cantidad de días debe ser mayor a 0.");
        }

        if (room.OccupantAge.HasValue && (room.OccupantAge.Value <= 0 || room.OccupantAge.Value > 125))
        {
            return (false, "La edad del huésped debe estar entre 1 y 125 años.");
        }

        if (_repository.GetByNumber(room.Number) != null)
        {
            return (false, $"La habitación #{room.Number} ya está registrada.");
        }

        room.Status = RoomStatusHelper.ResolveRoomStatus(
            room.OccupantFirstName,
            room.OccupantLastName,
            room.OccupantId,
            room.Status);

        bool inserted = _repository.Insert(room);
        if (inserted)
        {
            InvalidateCache();
            return (true, $"Habitación #{room.Number} registrada correctamente.");
        }

        return (false, "No se pudo registrar la habitación.");
    }

    // Actualización (permite cambiar solo los campos enviados)
    public (bool Success, string Message) UpdateRoom(
        int number,
        decimal? newPricePerNight,
        int? newDays,
        string? newStatus,
        string? occupantFirstName = null,
        string? occupantLastName = null,
        string? occupantId = null,
        int? occupantAge = null)
    {
        var current = _repository.GetByNumber(number);
        if (current == null)
        {
            return (false, $"No existe la habitación #{number}.");
        }

        if (newPricePerNight.HasValue && newPricePerNight.Value <= 0)
        {
            return (false, "La tarifa por noche debe ser mayor a 0.");
        }

        if (newDays.HasValue && newDays.Value <= 0)
        {
            return (false, "La cantidad de días debe ser mayor a 0.");
        }

        if (occupantAge.HasValue && (occupantAge.Value <= 0 || occupantAge.Value > 125))
        {
            return (false, "La edad del huésped debe estar entre 1 y 125 años.");
        }

        decimal finalPrice = newPricePerNight ?? current.PricePerNight;
        int finalDays = newDays ?? current.Days;
        string finalStatus = RoomStatusHelper.ResolveRoomStatus(
            occupantFirstName,
            occupantLastName,
            occupantId,
            newStatus ?? current.Status);

        bool updated = _repository.Update(
            number,
            finalPrice,
            finalDays,
            finalStatus,
            occupantFirstName,
            occupantLastName,
            occupantId,
            occupantAge);

        if (updated)
        {
            InvalidateCache();
            return (true, $"Habitación #{number} actualizada correctamente.");
        }

        return (false, "No se pudo actualizar la habitación.");
    }

    // Sobrecarga para actualizar solo el estado
    public (bool Success, string Message) UpdateRoom(int number, string newStatus)
    {
        var current = _repository.GetByNumber(number);
        if (current == null)
        {
            return (false, $"No existe la habitación #{number}.");
        }

        return UpdateRoom(
            number,
            current.PricePerNight,
            current.Days,
            newStatus,
            current.OccupantFirstName,
            current.OccupantLastName,
            current.OccupantId,
            current.OccupantAge);
    }

    // Eliminación
    public (bool Success, string Message) DeleteRoom(int number)
    {
        if (_repository.GetByNumber(number) == null)
        {
            return (false, $"No existe la habitación #{number}.");
        }

        bool deleted = _repository.Delete(number);
        if (deleted)
        {
            InvalidateCache();
            return (true, $"Habitación #{number} eliminada correctamente.");
        }

        return (false, "No se pudo eliminar la habitación.");
    }

    private void InvalidateCache()
    {
        _roomsCache = null;
    }
}
