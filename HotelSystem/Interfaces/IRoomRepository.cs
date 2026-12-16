using HotelSystem.Entities;

namespace HotelSystem.Interfaces;

//Bestämmer vilka metoder RoomRepository ska innehålla
public interface IRoomRepository
{
    List<Room> GetAll();
    int Add(Room room);
    Room? GetById(int roomId);
    int Update(Room room);
    int DeleteById(int roomId);
    List<Room> GetAvailableRooms(DateTime arrivalDate, DateTime departureDate);

    List<RoomDetails> GetRoomDetails();
    List<RoomType> GetRoomTypes();
}