using HotelSystem.Interfaces;

namespace HotelSystem.UI;

//Hanterar huvudmenyn för hotellpersonalen
public class MainMenu
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IReviewRepository _reviewRepository;

    //Tar emot repositories för att kunna använda hotellets funktioner
    public MainMenu(
        IRoomRepository roomRepository,
        IBookingRepository bookingRepository,
        ICustomerRepository customerRepository,
        IReviewRepository reviewRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
        _customerRepository = customerRepository;
        _reviewRepository = reviewRepository;
    }

    //Visar menun tills personalen väljer att avsluta själva
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\nVälkommen till Hotellsystemet!");
            Console.WriteLine("Välj ditt menyval nedan:");
            Console.WriteLine("1: Visa alla rum");
            Console.WriteLine("2: Lägg till rum");
            Console.WriteLine("3: Ändra rum");
            Console.WriteLine("4: Ta bort rum");
            Console.WriteLine("5: Visa lediga rum");
            Console.WriteLine("6: Visa alla bokningar");
            Console.WriteLine("7: Skapa bokning");
            Console.WriteLine("8: Checka in gäst");
            Console.WriteLine("9: Checka ut gäst");
            Console.WriteLine("10: Registrera kund");
            Console.WriteLine("11: Lägg till recension");
            Console.WriteLine("12: Visa recensioner");
            Console.WriteLine("0: Avsluta");

            switch (Console.ReadLine())
            {
                case "1":
                new ListRooms(_roomRepository).Run();
                break;

                case "2":
                new AddRoom(_roomRepository).Run();
                break;

                case "3":
                new UpdateRoom(_roomRepository).Run();
                break;

                case "4":
                new DeleteRoom(_roomRepository).Run();
                break;

                case "5":
                new ListAvailableRooms(_roomRepository).Run();
                break;

                case "6":
                new ListBookings(_bookingRepository).Run();
                break;

                case "7":
                new CreateBooking(
                    _bookingRepository,
                    _roomRepository,
                    _customerRepository
                ).Run();
                break;

                case "8":
                new CheckIn(_bookingRepository, _roomRepository).Run();
                break;

                case "9":
                new CheckOut(_bookingRepository, _roomRepository).Run();
                break;

                case "10":
                new AddCustomer(_customerRepository).Run();
                break;

                case "11":
                new AddReview(
                    _reviewRepository,
                    _customerRepository
                ).Run();
                break;

                case "12":
                new ListReviews(_reviewRepository).Run();
                break;

                case "0":
                Console.WriteLine("Programmet avslutas.");
                return;

                case null:
                return;

                default:
                Console.WriteLine("Ogiltigt val eller funktionen är inte färdig.");
                break;
            }

        }
    }
}