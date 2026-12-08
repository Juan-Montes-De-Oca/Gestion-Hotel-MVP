using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Hotel.Domain;

namespace Hotel.Data;

public class RoomRepository
{
    private readonly string _connectionString;

    public RoomRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Room> GetAll()
    {
        var rooms = new List<Room>();
        const string query = @"SELECT Id, Number, Category, Type, PricePerNight, Days, Status, Details, FloorLevel, BedCount, HasJacuzzi, HasBalcony
                               FROM Rooms ORDER BY Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rooms.Add(MapRoom(reader));
        }

        return rooms;
    }

    public Room? GetByNumber(int number)
    {
        const string query = @"SELECT Id, Number, Category, Type, PricePerNight, Days, Status, Details, FloorLevel, BedCount, HasJacuzzi, HasBalcony
                               FROM Rooms WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Number", number);
        connection.Open();

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapRoom(reader) : null;
    }

    public bool Insert(Room room)
    {
        const string query = @"INSERT INTO Rooms
            (Number, Category, Type, PricePerNight, Days, Status, Details, FloorLevel, BedCount, HasJacuzzi, HasBalcony)
            VALUES (@Number, @Category, @Type, @PricePerNight, @Days, @Status, @Details, @FloorLevel, @BedCount, @HasJacuzzi, @HasBalcony)";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Number", room.Number);
        command.Parameters.AddWithValue("@Category", room.Category);
        command.Parameters.AddWithValue("@Type", room.Type);
        command.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
        command.Parameters.AddWithValue("@Days", room.Days);
        command.Parameters.AddWithValue("@Status", room.Status);
        command.Parameters.AddWithValue("@Details", room.Details);

        if (room is SuiteRoom suite)
        {
            command.Parameters.AddWithValue("@FloorLevel", DBNull.Value);
            command.Parameters.AddWithValue("@BedCount", DBNull.Value);
            command.Parameters.AddWithValue("@HasJacuzzi", suite.HasJacuzzi);
            command.Parameters.AddWithValue("@HasBalcony", suite.HasBalcony);
        }
        else
        {
            var standard = room as StandardRoom;
            command.Parameters.AddWithValue("@FloorLevel", standard?.FloorLevel ?? 1);
            command.Parameters.AddWithValue("@BedCount", standard?.BedCount ?? 1);
            command.Parameters.AddWithValue("@HasJacuzzi", DBNull.Value);
            command.Parameters.AddWithValue("@HasBalcony", DBNull.Value);
        }

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool Update(int number, decimal newPricePerNight, int newDays, string newStatus)
    {
        const string query = @"UPDATE Rooms
                               SET PricePerNight = @PricePerNight, Days = @Days, Status = @Status
                               WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@PricePerNight", newPricePerNight);
        command.Parameters.AddWithValue("@Days", newDays > 0 ? newDays : 1);
        command.Parameters.AddWithValue("@Status", newStatus);
        command.Parameters.AddWithValue("@Number", number);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    public bool Delete(int number)
    {
        const string query = "DELETE FROM Rooms WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Number", number);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    private static Room MapRoom(SqlDataReader reader)
    {
        int id = reader.GetInt32(0);
        int number = reader.GetInt32(1);
        string category = reader.GetString(2);
        string type = reader.GetString(3);
        decimal pricePerNight = reader.GetDecimal(4);
        int days = reader.GetInt32(5);
        string status = reader.GetString(6);
        string details = reader.IsDBNull(7) ? "Estándar" : reader.GetString(7);

        if (category.Equals("Suite", StringComparison.OrdinalIgnoreCase))
        {
            bool hasJacuzzi = !reader.IsDBNull(10) && reader.GetBoolean(10);
            bool hasBalcony = !reader.IsDBNull(11) && reader.GetBoolean(11);
            return new SuiteRoom(number, type, pricePerNight, days, status, details, hasJacuzzi, hasBalcony) { Id = id };
        }

        int floorLevel = reader.IsDBNull(8) ? 1 : reader.GetInt32(8);
        int bedCount = reader.IsDBNull(9) ? 1 : reader.GetInt32(9);
        return new StandardRoom(number, type, pricePerNight, days, status, details, floorLevel, bedCount) { Id = id };
    }
}