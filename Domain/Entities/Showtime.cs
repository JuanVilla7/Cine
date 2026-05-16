namespace Domain.Entities;

public class Showtime
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int CinemaHallId { get; set; }
    public DateTime DateTime { get; set; }
    public decimal BasePrice { get; set; }

    public Movie Movie { get; set; } = null!;
    public CinemaHall CinemaHall { get; set; } = null!;
}