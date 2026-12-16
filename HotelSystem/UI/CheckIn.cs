using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Checkar in en gäst som har en bokning
public class CheckIn
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;

    public CheckIn(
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

        //Kontrollerar att rummet inte redan är upptaget
        var room = _roomRepository.GetRoomDetails()
            .FirstOrDefault(room => room.Id == roomId);

        if (room == null || room.Status != "Ledigt")
        {
            Console.WriteLine("Rummet är inte ledigt.");
            return;
        }

        int result = _bookingRepository.CheckIn(bookingId, roomId);

        if (result > 0)
        {
            Console.WriteLine("Gästen har checkats in.");
        }
        else
        {
            Console.WriteLine("Gästen kunde inte checkas in.");
        }
    }
}
    
    
