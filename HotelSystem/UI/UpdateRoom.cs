using HotelSystem.Interfaces;
using HotelSystem.BusinessLogic;

namespace HotelSystem.UI;

//Ändrar info om ett befintligt rum
public class UpdateRoom
{
    private readonly IRoomRepository _roomRepository;

    public UpdateRoom(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        new ListRooms(_roomRepository).Run();

        Console.WriteLine("Ange ID på rummet du vill ändra:");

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

        Console.WriteLine("Ange nytt pris:");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) ||
            !HotelRules.IsValidPrice(price))
        {
            Console.WriteLine("Ogiltigt pris.");
            return;
        }

        //Visar vilka rumstyper som finns
        var roomTypes = _roomRepository.GetRoomTypes();

        foreach (var roomType in roomTypes)
        {
            Console.WriteLine($"{roomType.Id}: {roomType.Name}");
        }

        Console.WriteLine("Ange ID på rumstyp:");

        if (!int.TryParse(Console.ReadLine(), out int roomTypeId) ||
            !roomTypes.Any(roomType => roomType.Id == roomTypeId))
        {
            Console.WriteLine("Ogiltig rumstyp.");
            return;
        }

        Console.WriteLine("1: Tillgängligt för bokning");
        Console.WriteLine("2: Ej tillgängligt för bokning");

        string? choice = Console.ReadLine();

        if (choice != "1" && choice != "2")
        {
            Console.WriteLine("Ogiltigt val.");
            return;
        }

        room.Price = price;
        room.RoomTypeId = roomTypeId;
        room.IsAvailable = choice == "1";

        _roomRepository.Update(room);

        Console.WriteLine("Rummets information har uppdaterats.");
    }
}