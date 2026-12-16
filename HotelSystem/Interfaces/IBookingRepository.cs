using HotelSystem.Entities;

namespace HotelSystem.Interfaces;

//Bestämmer vilka metoder BookingRepository ska innehålla
public interface IBookingRepository
{
    List<Booking> GetAll();
    List<BookingDetails> GetBookingDetails();
    int CreateBooking(Booking booking, int roomId);
    int CheckIn(int bookingId, int roomId);
    int CheckOut(int bookingId, int roomId);
}