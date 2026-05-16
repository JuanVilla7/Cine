namespace Domain.Entities;

public enum SeatStatus
{
    Available,
    Reserved,
    Occupied,
    Maintenance
}

public class Seat
{
    public int Id { get; set; }
    public int CinemaHallId { get; set; }
    public string Row { get; set; } = string.Empty;
    public int Number { get; set; }
    public SeatStatus Status { get; set; }

    public CinemaHall CinemaHall { get; set; } = null!;
}