using HotelSystem.Interfaces;
using HotelSystem.Entities;

namespace HotelSystem.UI;

//Lägger till en recension från en kund
public class AddReview
{
    private readonly IReviewRepository _reviewRepository;
    private readonly ICustomerRepository _customerRepository;

    public AddReview(
        IReviewRepository reviewRepository,
        ICustomerRepository customerRepository)
    {
        _reviewRepository = reviewRepository;
        _customerRepository = customerRepository;
    }

    public void Run()
    {
        foreach (var customer in _customerRepository.GetAll())
        {
            Console.WriteLine($"{customer.Id}: {customer.Name}");
        }

        Console.WriteLine("Ange kundens ID:");

        if (!int.TryParse(Console.ReadLine(), out int customerId) ||
            _customerRepository.GetById(customerId) == null)
        {
            Console.WriteLine("Ogiltig kund.");
            return;
        }

        Console.WriteLine("Ange kundens recension:");
        string? comment = Console.ReadLine();

        //Kontrollerar att recensionen inte är tom
        if (string.IsNullOrWhiteSpace(comment))
        {
            Console.WriteLine("Recensionen får inte vara tom.");
            return;
        }

        var review = new Review
        {
            CustomerId = customerId,
            Comment = comment
        };

        _reviewRepository.Add(review);

        Console.WriteLine("Recensionen har sparats.");
    }
}