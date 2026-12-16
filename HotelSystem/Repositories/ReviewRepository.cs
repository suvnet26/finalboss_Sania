using Dapper;
using HotelSystem.Entities;
using MySql.Data.MySqlClient;
using HotelSystem.Interfaces;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med kundernas recensioner att göra
public class ReviewRepository : IReviewRepository
{
    private readonly string _connectionString;

    //Tar emot anslutningsuppgifter till databasen
    public ReviewRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Lägger till en recension och sparar dagens datum
    public int Add(Review review)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"INSERT INTO Review (Comment, ReviewDate, CustomerId)
            VALUES (@Comment, CURDATE(), @CustomerId)",
        review);
    }

    //Hämtar alla recensioner från databasen
    public List<Review> GetAll()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<Review>(
            "SELECT Id, Comment, ReviewDate, CustomerId FROM Review").ToList();
        
    }
}