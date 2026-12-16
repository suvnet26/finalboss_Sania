namespace HotelSystem.Entities;

//info om bokningen, kunden och det bokade rummet
public class BookingDetails
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int RoomNumber { get; set; }
    public DateTime ArrivalDate { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime? CheckinDate { get; set; }
    public DateTime? CheckoutDate { get; set; }
}