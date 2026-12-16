
using Dapper;
using HotelSystem.Entities;
using MySql.Data.MySqlClient;
using HotelSystem.Interfaces;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med bokning o göra
public class BookingRepository : IBookingRepository
{
    private readonly string _connectionString;

    //tar emot anslutningsuppgifter till databasen
    public BookingRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    //hämtar alla bokningar från databasen
    public List<Booking> GetAll()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<Booking>(
            "SELECT Id, ArrivalDate, DepartureDate, CustomerId FROM Booking").ToList();
        
    }

    //Hämtar bokningar med kundens namn o rumsnummer
    public List<BookingDetails> GetBookingDetails()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<BookingDetails>(
            @"SELECT Booking.Id AS BookingId,
            Customer.Name AS CustomerName,
            Room.RoomNumber,
            Booking.ArrivalDate,
            Booking.DepartureDate,
            BookingRoom.CheckinDate,
            BookingRoom.CheckoutDate
            FROM Booking
            JOIN Customer ON Booking.CustomerId = Customer.Id
            JOIN BookingRoom ON Booking.Id = BookingRoom.BookingId
            JOIN Room ON BookingRoom.RoomId = Room.Id
            ORDER BY Booking.ArrivalDate").ToList();
    }

    //skapar en bokning och kopplar den till ett ledigt rum
    public int CreateBooking(Booking booking, int roomId)
    {
        using var db = new MySqlConnection(_connectionString);
        db.Open();

        //Använder en transaction så att båda delarna av bokningen sparas tillsammans
        using var transaction = db.BeginTransaction();

        //Kontrollerar att rummet är ledigt under perioden
        var room = db.QuerySingleOrDefault<Room>(
            @"SELECT Id, RoomNumber, Price, IsAvailable, RoomTypeId
            FROM Room
            WHERE Id = @RoomId
            AND IsAvailable = TRUE
            AND Id NOT IN (
            SELECT BookingRoom.RoomId
            FROM BookingRoom
            JOIN Booking ON BookingRoom.BookingId = Booking.Id
            WHERE Booking.ArrivalDate < @DepartureDate
            AND Booking.DepartureDate > @ArrivalDate
        )
        FOR UPDATE",
        new
        {
            RoomId = roomId,
            booking.ArrivalDate,
            booking.DepartureDate
        }, transaction);

        if (room == null || booking.DepartureDate <= booking.ArrivalDate)
        {
            transaction.Rollback();
        return 0;
        }

        //sparar bokningen i tabellen booking
        db.Execute(
            @"INSERT INTO Booking (ArrivalDate, DepartureDate, CustomerId)
            VALUES (@ArrivalDate, @DepartureDate, @CustomerId)",
            booking, transaction);

            //Hämtar id för bokningen som precis skapades
            int bookingId = db.ExecuteScalar<int>(
                "SELECT LAST_INSERT_ID()", transaction: transaction);

                //Kopplar rummet till bokningen o sparar rummets pris
                db.Execute(
                    @"INSERT INTO BookingRoom (BookingId, RoomId, Price)
                    VALUES (@BookingId, @RoomId, @Price)",
                    new
                    {
                        BookingId = bookingId,
                        RoomId = roomId,
                        Price = room.Price
                    }, transaction);
                    
                    transaction.Commit();

                    return bookingId;
        
    }

    //checkar in gästen och sparar aktuellt datum o tid
    public int CheckIn(int bookingId, int roomId)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"UPDATE BookingRoom
            SET CheckinDate = NOW()
            WHERE BookingId = @BookingId
            AND RoomId = @RoomId
            AND CheckinDate IS NULL
            AND CheckoutDate IS NULL",
            new { BookingId = bookingId, RoomId = roomId });
        
    }

    //checkar ut gästen och sparar aktuellt datum o tid
    public int CheckOut(int bookingId, int roomId)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"UPDATE BookingRoom
            SET CheckoutDate = NOW()
            WHERE BookingId = @BookingId
            AND RoomId = @RoomId
            AND CheckinDate IS NOT NULL
            AND CheckoutDate IS NULL",
            new { BookingId = bookingId, RoomId = roomId });
        
    }

}