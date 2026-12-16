using HotelSystem.Interfaces;
using HotelSystem.BusinessLogic;

namespace HotelSystem.UI;

//Visar vilka rum som är lediga under en vald period
public class ListAvailableRooms
{
    private readonly IRoomRepository _roomRepository;

    public ListAvailableRooms(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        Console.WriteLine("Ange ankomstdatum (yyyy-MM-dd):");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime arrivalDate))
        {
            Console.WriteLine("Ogiltigt datum.");
            return;
        }

        Console.WriteLine("Ange avresedatum (yyyy-MM-dd):");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime departureDate))
        {
            Console.WriteLine("Ogiltigt datum.");
            return;
        }

        //Kontrollerar att avresedatum är efter ankomstdatum
        if (!HotelRules.IsValidBookingDates(arrivalDate, departureDate))
        {
            Console.WriteLine("Avresedatum måste vara efter ankomstdatum.");
            return;
        }

        var rooms = _roomRepository.GetAvailableRooms(
            arrivalDate, departureDate);

        if (rooms.Count == 0)
        {
            Console.WriteLine("Det finns inga lediga rum.");
            return;
        }

        Console.WriteLine("Lediga rum under vald period:");

        foreach (var room in rooms)
        {
            Console.WriteLine($"Id: {room.Id}, Rum: {room.RoomNumber}, Pris: {room.Price} kr");
        }
    }
}