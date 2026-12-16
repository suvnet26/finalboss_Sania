using Dapper;
using MySql.Data.MySqlClient;
using HotelSystem.Entities;
using HotelSystem.Interfaces;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med hotellrummet att göra
public class RoomRepository : IRoomRepository
{
    private readonly string _connectionString;

    //Tar emot anslutningsuppgifter till databasen
    public RoomRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Hämtar alla rum från databasen och returnerar dem i en lista 
    public List<Room> GetAll()
    {
        using var db = new MySqlConnection(_connectionString);
        return db.Query<Room>(
            "SELECT Id, RoomNumber, Price, IsAvailable, RoomTypeId FROM Room").ToList();
        
    }

    //Lägger till ett nytt rum i databasen
    public int Add(Room room)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"INSERT INTO Room (RoomNumber, Price, IsAvailable, RoomTypeId)
            VALUES (@RoomNumber, @Price, @IsAvailable, @RoomTypeId)",
        room);
    }

    //Hämtar ett specifikt rum med hjälp av rummets Id
    public Room? GetById(int roomId)
    {
        using var db = new MySqlConnection(_connectionString);
        return db.QuerySingleOrDefault<Room>(
            "SELECT Id, RoomNumber, Price, IsAvailable, RoomTypeId FROM Room WHERE Id = @Id",
            new { Id = roomId });
    }

    //Ändrar uppgifterna för ett rum i databasen
    public int Update(Room room)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"UPDATE Room
            SET RoomNumber = @RoomNumber,
            Price = @Price,
            IsAvailable = @IsAvailable,
            RoomTypeId = @RoomTypeId
            WHERE Id = @Id",
        room);
    }

    //Tar bort ett rum om det inte finns några bokningar 
    public int DeleteById(int roomId)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"DELETE FROM Room
            WHERE Id = @Id
            AND Id NOT IN (SELECT RoomId FROM BookingRoom)",
            new { Id = roomId });
    }

    //Hämta rum som är lediga mellan de valda datumen
    public List<Room> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<Room>(
            @"SELECT Id, RoomNumber, Price, IsAvailable, RoomTypeId
            FROM Room
            WHERE IsAvailable = TRUE
            AND Id NOT IN (
            SELECT BookingRoom.RoomId
            FROM BookingRoom
            JOIN Booking ON BookingRoom.BookingId = Booking.Id
            WHERE Booking.ArrivalDate < @DepartureDate
            AND Booking.DepartureDate > @ArrivalDate
            )",
            new { ArrivalDate = arrivalDate, DepartureDate = departureDate }).ToList();
        
    }

    //Hämtar alla rum med rumstyp, pris och status
    public List<RoomDetails> GetRoomDetails()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<RoomDetails>(
             @"SELECT Room.Id,
                 Room.RoomNumber,
                 RoomType.Name AS RoomTypeName,
                 Room.Price,
                 CASE
                 WHEN Room.Id IN (
                 SELECT RoomId
                 FROM BookingRoom
                 WHERE CheckinDate IS NOT NULL
                 AND CheckoutDate IS NULL
               ) THEN 'Upptaget'
                 WHEN Room.IsAvailable = FALSE THEN 'Ej tillgängligt'
                 ELSE 'Ledigt'
                 END AS Status
                 FROM Room
                 JOIN RoomType ON Room.RoomTypeId = RoomType.Id
                 ORDER BY Room.RoomNumber").ToList();
        
    }

    //Hämtar alla rumstyper från databasen
    public List<RoomType> GetRoomTypes()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<RoomType>(
            "SELECT Id, Name FROM RoomType"
        ).ToList();
    }
}