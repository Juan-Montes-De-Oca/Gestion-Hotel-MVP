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

    // Consultas
    public List<Room> GetAll()
    {
        var rooms = new List<Room>();
        const string query = @"SELECT Id, Number, Category, Type, PricePerNight, Days, Status, Details,
                                      FloorLevel, BedCount, HasJacuzzi, HasBalcony,
                                      OccupantFirstName, OccupantLastName, OccupantId, OccupantAge
                               FROM Rooms
                               ORDER BY Number";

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
        const string query = @"SELECT Id, Number, Category, Type, PricePerNight, Days, Status, Details,
                                      FloorLevel, BedCount, HasJacuzzi, HasBalcony,
                                      OccupantFirstName, OccupantLastName, OccupantId, OccupantAge
                               FROM Rooms
                               WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Number", number);
        connection.Open();

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapRoom(reader);
        }

        return null;
    }

    // Registro
    public bool Insert(Room room)
    {
        const string query = @"INSERT INTO Rooms
            (Number, Category, Type, PricePerNight, Days, Status, Details,
             FloorLevel, BedCount, HasJacuzzi, HasBalcony,
             OccupantFirstName, OccupantLastName, OccupantId, OccupantAge)
            VALUES
            (@Number, @Category, @Type, @PricePerNight, @Days, @Status, @Details,
             @FloorLevel, @BedCount, @HasJacuzzi, @HasBalcony,
             @OccupantFirstName, @OccupantLastName, @OccupantId, @OccupantAge)";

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

        AddOccupantParameters(command, room.OccupantFirstName, room.OccupantLastName, room.OccupantId, room.OccupantAge);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    // Actualización
    public bool Update(
        int number,
        decimal newPricePerNight,
        int newDays,
        string newStatus,
        string? occupantFirstName,
        string? occupantLastName,
        string? occupantId,
        int? occupantAge)
    {
        const string query = @"UPDATE Rooms
                               SET PricePerNight = @PricePerNight,
                                   Days = @Days,
                                   Status = @Status,
                                   OccupantFirstName = @OccupantFirstName,
                                   OccupantLastName = @OccupantLastName,
                                   OccupantId = @OccupantId,
                                   OccupantAge = @OccupantAge
                               WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@PricePerNight", newPricePerNight);
        command.Parameters.AddWithValue("@Days", newDays > 0 ? newDays : 1);
        command.Parameters.AddWithValue("@Status", newStatus);
        command.Parameters.AddWithValue("@Number", number);

        AddOccupantParameters(command, occupantFirstName, occupantLastName, occupantId, occupantAge);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    // Eliminación
    public bool Delete(int number)
    {
        const string query = "DELETE FROM Rooms WHERE Number = @Number";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Number", number);

        connection.Open();
        return command.ExecuteNonQuery() > 0;
    }

    // Métodos auxiliares
    private static void AddOccupantParameters(
        SqlCommand command,
        string? firstName,
        string? lastName,
        string? occupantId,
        int? occupantAge)
    {
        command.Parameters.AddWithValue("@OccupantFirstName",
            string.IsNullOrWhiteSpace(firstName) ? DBNull.Value : firstName.Trim());
        command.Parameters.AddWithValue("@OccupantLastName",
            string.IsNullOrWhiteSpace(lastName) ? DBNull.Value : lastName.Trim());
        command.Parameters.AddWithValue("@OccupantId",
            string.IsNullOrWhiteSpace(occupantId) ? DBNull.Value : occupantId.Trim());
        command.Parameters.AddWithValue("@OccupantAge",
            occupantAge.HasValue && occupantAge.Value > 0 ? occupantAge.Value : DBNull.Value);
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

        string? occupantFirstName = reader.IsDBNull(12) ? null : reader.GetString(12);
        string? occupantLastName = reader.IsDBNull(13) ? null : reader.GetString(13);
        string? occupantId = reader.IsDBNull(14) ? null : reader.GetString(14);
        int? occupantAge = reader.IsDBNull(15) ? null : reader.GetInt32(15);

        if (category.Equals("Suite", StringComparison.OrdinalIgnoreCase))
        {
            bool hasJacuzzi = !reader.IsDBNull(10) && reader.GetBoolean(10);
            bool hasBalcony = !reader.IsDBNull(11) && reader.GetBoolean(11);

            var suite = new SuiteRoom(
                number, type, pricePerNight, days, status, details,
                hasJacuzzi, hasBalcony,
                occupantFirstName, occupantLastName, occupantId, occupantAge);
            suite.Id = id;
            return suite;
        }

        int floorLevel = reader.IsDBNull(8) ? 1 : reader.GetInt32(8);
        int bedCount = reader.IsDBNull(9) ? 1 : reader.GetInt32(9);

        var standard = new StandardRoom(
            number, type, pricePerNight, days, status, details,
            floorLevel, bedCount,
            occupantFirstName, occupantLastName, occupantId, occupantAge);
        standard.Id = id;
        return standard;
    }
}
