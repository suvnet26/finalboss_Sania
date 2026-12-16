namespace HotelSystem.Entities;

//innehåller info om rummet, rumstypen, priset och status
public class RoomDetails
{
    public int Id { get; set; }
    public int RoomNumber { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
}