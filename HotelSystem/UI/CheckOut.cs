using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Checkar ut en gäst
public class CheckOut
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;

    public CheckOut(
        IBookingRepository bookingRepository,
        IRoomRepository roomRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        new ListBookings(_bookingRepository).Run();

        Console.WriteLine("Ange bokningens ID:");

        if (!int.TryParse(Console.ReadLine(), out int bookingId))
        {
            Console.WriteLine("Ogiltigt boknings-ID.");
            return;
        }

        new ListRooms(_roomRepository).Run();

        Console.WriteLine("Ange rummets ID:");

        if (!int.TryParse(Console.ReadLine(), out int roomId))
        {
            Console.WriteLine("Ogiltigt rums-ID.");
            return;
        }

        int result = _bookingRepository.CheckOut(bookingId, roomId);

        if (result > 0)
        {
            Console.WriteLine("Gästen har checkats ut.");
        }
        else
        {
            Console.WriteLine("Gästen kunde inte checkas ut.");
        }
    }
}