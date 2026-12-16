using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Tar bort ett rum från hotellet
public class DeleteRoom
{
    private readonly IRoomRepository _roomRepository;
    public DeleteRoom(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        new ListRooms(_roomRepository).Run();

        Console.WriteLine("Ange ID på rummet du vill ta bort:");

        if (!int.TryParse(Console.ReadLine(), out int roomId))
        {
            Console.WriteLine("Ogiltigt ID.");
            return;
        }

        var room = _roomRepository.GetById(roomId);

        if (room == null)
        {
            Console.WriteLine("Rummet hittades inte.");
            return;
        }

        int result = _roomRepository.DeleteById(roomId);

        if (result > 0)
        {
            Console.WriteLine("Rummet har tagits bort.");
        }
        else
        {
            Console.WriteLine("Rummet kan inte tas bort eftersom det har bokningar.");
        }
    }

}