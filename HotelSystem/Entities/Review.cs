namespace HotelSystem.Entities;

//info om kundens recension
public class Review
{
    public int Id { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
    public int CustomerId { get; set; }
}