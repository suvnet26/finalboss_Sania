using HotelSystem.Entities;

namespace HotelSystem.Interfaces;

//Bestämmer vilka metoder CustomerRepository ska innehålla
public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer? GetById(int customerId);
    int Add(Customer customer);
}