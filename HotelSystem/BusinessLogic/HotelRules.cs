namespace HotelSystem.BusinessLogic;

//Hantera affärsregler för hotellsystemet
public static class HotelRules
{
    //Kontrollerar att priset inte är negativt
    public static bool IsValidPrice(decimal price)
    {
        return price >= 0;
    }

    //Kontrollerar att avresedatum är efter ankomst datumet
    public static bool IsValidBookingDates(DateTime arrivalDate, DateTime departureDate)
    {
        return departureDate.Date > arrivalDate.Date;
    }
}