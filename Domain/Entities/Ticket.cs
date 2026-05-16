namespace Domain.Entities;

public class Ticket
{
    public int Id { get; set; }
    public int ShowtimeId { get; set; }
    public int UserId { get; set; }
    public int SeatId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal FinalPrice { get; set; }

    public Showtime Showtime { get; set; } = null!;
    public User User { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}