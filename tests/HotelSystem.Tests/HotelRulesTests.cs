using HotelSystem.BusinessLogic;


namespace HotelSystem.Tests;

public class HotelRulesTests
{
    //Testar så att ett neggativt rums pris inte godkänns
    [Fact]
    public void NegativePriceIsNotValid()
    {
        bool result = HotelRules.IsValidPrice(-100);

        Assert.False(result);
    }

    //Testar så att avresedatumet inte får vara före ankomstdatumet
    [Fact]
    public void InvalidBookingDates()
    {
        DateTime arrivalDate = new DateTime(2026, 12, 20);
        DateTime departureDate = new DateTime(2026, 12, 18);

        bool result = HotelRules.IsValidBookingDates(arrivalDate, departureDate);

        Assert.False(result);
    }
}