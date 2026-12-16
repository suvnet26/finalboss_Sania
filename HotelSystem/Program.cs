using HotelSystem.Repositories;
using System.Data;
using MySql.Data.MySqlClient;
using HotelSystem.UI;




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

//Skapar repositories som personalens meny behöver
var roomRepository = new RoomRepository(connectionString);
var bookingRepository = new BookingRepository(connectionString);
var customerRepository = new CustomerRepository(connectionString);
var reviewRepository = new ReviewRepository(connectionString);

//Skapar huvudmenyn och skickar med våra repositories
var menu = new MainMenu(
    roomRepository,
    bookingRepository,
    customerRepository,
    reviewRepository);

//Startar huvudmenyn
menu.Run();



