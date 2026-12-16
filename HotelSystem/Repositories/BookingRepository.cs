
using Dapper;
using HotelSystem.Entities;
using MySql.Data.MySqlClient;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med bokning o göra
public class BookingRepository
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
}