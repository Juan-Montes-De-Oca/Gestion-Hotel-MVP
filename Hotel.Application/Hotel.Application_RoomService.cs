using System;
using System.Collections.Generic;
using System.Linq;
using Hotel.Data;
using Hotel.Domain;

namespace Hotel.Application;

public class RoomService
{
    private readonly RoomRepository _repository;
    private readonly object _cacheLock = new object();
    private List<Room>? _roomsCache;
    private DateTime _lastCacheUpdateUtc;
    private readonly TimeSpan _cacheTtl = TimeSpan.FromSeconds(30);

    public RoomService(RoomRepository repository)
    {
        _repository = repository;
    }

    public List<Room> GetAllRooms()
    {
        lock (_cacheLock)
        {
            if (_roomsCache != null && (DateTime.UtcNow - _lastCacheUpdateUtc) < _cacheTtl)
            {
                return new List<Room>(_roomsCache);
            }

            _roomsCache = _repository.GetAll();
            _lastCacheUpdateUtc = DateTime.UtcNow;
            return new List<Room>(_roomsCache);
        }
    }

    public Room? Search(int roomNumber)
    {
        return GetAllRooms().FirstOrDefault(r => r.Matches(roomNumber));
    }

    public List<Room> Search(string keyword)
    {
        return GetAllRooms().Where(r => r.Matches(keyword)).ToList();
    }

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

        if (!RoomStatusHelper.IsValidAge(room.OccupantAge))
        {
            return (false, $"La edad del huésped debe estar entre 1 y {RoomStatusHelper.MaxOccupantAge} años.");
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

        if (!RoomStatusHelper.IsValidAge(occupantAge))
        {
            return (false, $"La edad del huésped debe estar entre 1 y {RoomStatusHelper.MaxOccupantAge} años.");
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
        lock (_cacheLock)
        {
            _roomsCache = null;
        }
    }
}
