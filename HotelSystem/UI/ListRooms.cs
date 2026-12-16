using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Visar alla rum med deras information
public class ListRooms
{
    private readonly IRoomRepository _roomRepository;

    public ListRooms(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        Console.WriteLine("Alla rum:");

        var rooms = _roomRepository.GetRoomDetails();

        foreach (var room in rooms)
        {
            Console.WriteLine($"Id: {room.Id}, Rum: {room.RoomNumber}, Rumstyp: {room.RoomTypeName}, Pris: {room.Price} kr, Status: {room.Status}");
        }
    }
}