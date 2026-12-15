namespace HotelSystem.Entities;

//info om kundens bokning
public class Booking
{
    public int Id { get; set; }
    public DateTime ArrivalDate { get; set; }
    public DateTime DepartureDate { get; set; }
    public int CustomerId { get; set; }
}