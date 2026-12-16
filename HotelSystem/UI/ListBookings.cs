using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Visar alla bokningar och deras status
public class ListBookings
{
    private readonly IBookingRepository _bookingRepository;

    public ListBookings(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public void Run()
    {
        Console.WriteLine("Alla bokningar:");

        var bookings = _bookingRepository.GetBookingDetails();

        foreach (var booking in bookings)
        {
            string status = "Bokad";

            if (booking.CheckoutDate != null)
            {
                status = "Utcheckad";
            }
            else if (booking.CheckinDate != null)
            {
                status = "Incheckad";
            }

            Console.WriteLine($"Boknings-ID: {booking.BookingId}");
            Console.WriteLine($"Kund: {booking.CustomerName}");
            Console.WriteLine($"Rum: {booking.RoomNumber}");
            Console.WriteLine($"Ankomst: {booking.ArrivalDate:yyyy-MM-dd}");
            Console.WriteLine($"Avresa: {booking.DepartureDate:yyyy-MM-dd}");
            Console.WriteLine($"Status: {status}");
            Console.WriteLine();
        }
    }
}