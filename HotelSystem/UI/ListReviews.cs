using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Visar alla recensioner
public class ListReviews
{
    private readonly IReviewRepository _reviewRepository;

    public ListReviews(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public void Run()
    {
        Console.WriteLine("Alla recensioner:");

        var reviews = _reviewRepository.GetAll();

        if (reviews.Count == 0)
        {
            Console.WriteLine("Det finns inga recensioner.");
            return;
        }

        foreach (var review in reviews)
        {
            Console.WriteLine($"Kund-ID: {review.CustomerId}");
            Console.WriteLine($"Datum: {review.ReviewDate:yyyy-MM-dd}");
            Console.WriteLine($"Recension: {review.Comment}");
            Console.WriteLine();
        }
    }
}
