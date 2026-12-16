using HotelSystem.Interfaces;
using HotelSystem.Entities;
using HotelSystem.BusinessLogic;

namespace HotelSystem.UI;

//Lägger till ett nytt rum
public class AddRoom
{
    private readonly IRoomRepository _roomRepository;
    public AddRoom(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public void Run()
    {
        Console.WriteLine("Ange Rumsnummer:");

        if (!int.TryParse(Console.ReadLine(), out int roomNumber) || roomNumber <= 0)
        {
            Console.WriteLine("Ogiltigt rumsnummer.");
            return;
        }

        //Kontrollera att rumsnumret inte redan finns
        foreach (var room in _roomRepository.GetAll())
        {
            if (room.RoomNumber == roomNumber)
            {
                Console.WriteLine("Rumsnumret finns redan.");
                return;
            }
        }

        Console.WriteLine("Ange pris:");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) || !HotelRules.IsValidPrice(price))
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

        if (!int.TryParse(Console.ReadLine(), out int roomTypeId)||
        !roomTypes.Any(roomType => roomType.Id == roomTypeId))
        {
            Console.WriteLine("Ogiltig rumstyp.");
            return;
        }

        var newRoom = new Room
        {
            RoomNumber = roomNumber,
            Price = price,
            RoomTypeId = roomTypeId,
            IsAvailable = true
        };

        _roomRepository.Add(newRoom);

        Console.WriteLine("Rumet har lagts till.");
    }
}