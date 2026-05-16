namespace Domain.Interfaces;

using System.Data;
using Domain.Entities;

public interface ISeatRepository
{
    Task<IEnumerable<Seat>> GetSeatByHall( int CinemaHallId);

    Task UpdateStatus(int seatId, SeatStatus newStatus); 



    
}