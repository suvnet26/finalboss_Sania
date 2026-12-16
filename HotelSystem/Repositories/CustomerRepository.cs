using Dapper;
using HotelSystem.Entities;
using MySql.Data.MySqlClient;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med kunden att göra
public class CustomerRepository
{
    private readonly string _connectionString;

    //Tar emot anslutningsuppgifter till databasen
    public CustomerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    //Hämtar alla kunder från databasen
    public List<Customer> GetAll()
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Query<Customer>(
            "SELECT Id, Name, Email, PhoneNumber FROM Customer").ToList();
        
    }
}