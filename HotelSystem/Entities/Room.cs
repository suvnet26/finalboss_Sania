namespace HotelSystem.Entities;

//Innehåller info om hotellrummet
public class Room
{
    public int Id { get; set; }
    public int RoomNumber { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public int RoomTypeId { get; set; }
}