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


