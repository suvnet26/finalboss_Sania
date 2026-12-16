using HotelSystem.Interfaces;
using HotelSystem.Entities;

namespace HotelSystem.UI;

// Registrerar en ny kund
public class AddCustomer
{
    private readonly ICustomerRepository _customerRepository;

    public AddCustomer(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void Run()
    {
        Console.WriteLine("Ange kundens namn:");
        string? name = Console.ReadLine();

        Console.WriteLine("Ange kundens e-post:");
        string? email = Console.ReadLine();

        Console.WriteLine("Ange kundens telefonnummer:");
        string? phoneNumber = Console.ReadLine();

        // Kontrollerar att alla uppgifter har fyllts i
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(phoneNumber))
        {
            Console.WriteLine("Alla uppgifter måste fyllas i.");
            return;
        }

        var customer = new Customer
        {
            Name = name,
            Email = email,
            PhoneNumber = phoneNumber
        };

        _customerRepository.Add(customer);

        Console.WriteLine("Kunden har registrerats.");
    }
}