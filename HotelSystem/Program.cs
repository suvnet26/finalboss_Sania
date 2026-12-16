using HotelSystem.Repositories;
using System.Data;
using MySql.Data.MySqlClient;




//Läser in uppgifterna från .env filen
DotNetEnv.Env.Load();

//Hämtar uppgifterna till databasen så mitt lösenord inte behöver skrivas direkt i koden
string connectionString = 
Environment.GetEnvironmentVariable("HOTELSYSTEM_CONNECTION_STRING")
?? throw new InvalidOperationException("Anslutningsuppgifter till databasen saknas.");

//Skapar kopplingen till databasen
using IDbConnection db = new MySqlConnection(connectionString);

//Öppnar anslutningen för att se om den fungerar
db.Open();

Console.WriteLine("Anslutninggen till databasen fungerar!");

//Stänger anslutningen efter testet
db.Close();

//Skapar repository för att kunna hämta rummen
var roomRepository = new RoomRepository(connectionString);

//Hämtar alla rum från databasen
var rooms = roomRepository.GetAll();

//Går igenom listan och skriver ut rummen
foreach (var room in rooms)
{
    Console.WriteLine($"Rum: {room.RoomNumber}, Pris: {room.Price} Kr");
}




