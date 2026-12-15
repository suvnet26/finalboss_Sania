namespace HotelSystem.Entities;

//Kopplar bokningen med rummet samt in och utcheckning
public class BookingRoom
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public decimal Price { get; set; }
    public DateTime? CheckinDate { get; set; }
    public DateTime? CheckoutDate { get; set; }
}