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

    public (bool Success, string Message) RegisterRoom(Room room)
    {
        if (room.Number <= 0)
        {
            return (false, "El número de habitación debe ser mayor a 0.");
        }

        if (_repository.GetByNumber(room.Number) != null)
        {
            return (false, $"La habitación #{room.Number} ya está registrada.");
        }

        bool inserted = _repository.Insert(room);
        if (inserted)
        {
            InvalidateCache();
        }

        return inserted
            ? (true, $"Habitación #{room.Number} registrada correctamente.")
            : (false, "No se pudo registrar la habitación.");
    }

    public (bool Success, string Message) UpdateRoom(int number, decimal newPricePerNight, int newDays, string newStatus)
    {
        if (_repository.GetByNumber(number) == null)
        {
            return (false, $"No existe la habitación #{number}.");
        }

        bool updated = _repository.Update(number, newPricePerNight, newDays, newStatus);
        if (updated)
        {
            InvalidateCache();
        }

        return updated
            ? (true, $"Habitación #{number} actualizada.")
            : (false, "No se pudo actualizar la habitación.");
    }

    public (bool Success, string Message) UpdateRoom(int number, string newStatus)
    {
        var current = _repository.GetByNumber(number);
        if (current == null)
        {
            return (false, $"No existe la habitación #{number}.");
        }

        return UpdateRoom(number, current.PricePerNight, current.Days, newStatus);
    }

    public (bool Success, string Message) DeleteRoom(int number)
    {
        bool deleted = _repository.Delete(number);
        if (deleted)
        {
            InvalidateCache();
        }

        return deleted
            ? (true, $"Habitación #{number} eliminada.")
            : (false, "No se pudo eliminar la habitación.");
    }

    private void InvalidateCache() => _roomsCache = null;
}