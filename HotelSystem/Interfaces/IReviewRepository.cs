using HotelSystem.Entities;

namespace HotelSystem.Interfaces;

//Bestämmer vilka metoder ReviewRepository ska innehålla
public interface IReviewRepository
{
    int Add(Review review);
    List<Review> GetAll();
}