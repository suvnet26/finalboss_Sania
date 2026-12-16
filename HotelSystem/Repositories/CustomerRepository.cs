using Dapper;
using HotelSystem.Entities;
using MySql.Data.MySqlClient;
using HotelSystem.Interfaces;

namespace HotelSystem.Repositories;

//Hanterar sql frågor som har med kunden att göra
public class CustomerRepository : ICustomerRepository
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

    //Hämtar en specifik kund med hjälp av kundens id
    public Customer? GetById(int customerId)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.QuerySingleOrDefault<Customer>(
            "SELECT Id, Name, Email, PhoneNumber FROM Customer WHERE Id = @Id",
            new { Id = customerId });
        
    }

    //Lägger till en ny kund i databasen
    public int Add(Customer customer)
    {
        using var db = new MySqlConnection(_connectionString);

        return db.Execute(
            @"INSERT INTO Customer (Name, Email, PhoneNumber)
            VALUES (@Name, @Email, @PhoneNumber)",
            customer);
        
    }
}