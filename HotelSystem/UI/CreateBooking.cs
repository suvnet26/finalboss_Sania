using HotelSystem.Interfaces;
using HotelSystem.Entities;
using HotelSystem.BusinessLogic;

namespace HotelSystem.UI;

//Skapar en ny bokning åt en kund
public class CreateBooking
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly ICustomerRepository _customerRepository;

    public CreateBooking(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository,
        ICustomerRepository customerRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
        _customerRepository = customerRepository;
    }

    public void Run()
    {
        //Visar registrerade kunder
        foreach (var customer in _customerRepository.GetAll())
        {
            Console.WriteLine($"{customer.Id}: {customer.Name}");
        }

        Console.WriteLine("Ange kundens ID:");

        if (!int.TryParse(Console.ReadLine(), out int customerId) ||
            _customerRepository.GetById(customerId) == null)
        {
            Console.WriteLine("Ogiltig kund.");
            return;
        }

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

        if (!HotelRules.IsValidBookingDates(arrivalDate, departureDate))
        {
            Console.WriteLine("Avresedatum måste vara efter ankomstdatum.");
            return;
        }

        //Hämtar lediga rum under vald period
        var rooms = _roomRepository.GetAvailableRooms(
            arrivalDate.Date, departureDate.Date);

        if (rooms.Count == 0)
        {
            Console.WriteLine("Det finns inga lediga rum.");
            return;
        }

        foreach (var room in rooms)
        {
            Console.WriteLine($"Id: {room.Id}, Rum: {room.RoomNumber}, Pris: {room.Price} kr");
        }

        Console.WriteLine("Ange ID på rummet du vill boka:");

        if (!int.TryParse(Console.ReadLine(), out int roomId) ||
            !rooms.Any(room => room.Id == roomId))
        {
            Console.WriteLine("Ogiltigt rum.");
            return;
        }

        var booking = new Booking
        {
            CustomerId = customerId,
            ArrivalDate = arrivalDate.Date,
            DepartureDate = departureDate.Date
        };

        int bookingId = _bookingRepository.CreateBooking(booking, roomId);

        if (bookingId > 0)
        {
            Console.WriteLine($"Bokningen har skapats. Boknings-ID: {bookingId}");
        }
        else
        {
            Console.WriteLine("Bokningen kunde inte skapas.");
        }
    }
}