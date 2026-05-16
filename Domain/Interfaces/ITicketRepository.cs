using System;
namespace Domain.Interfaces;
using Domain.Entities;

public interface ITicketRepository
{
    Task<Ticket> GetByIdAsync(int id);
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task AddAsync(Ticket ticket);
    Task<bool> IsSeatAvailableAsync(int seatId, int showtimeId);
}