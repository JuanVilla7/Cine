namespace Domain.Interfaces;
using Domain.Entities;

public interface IMovieExternalService
{
    Task<Movie> GetMovieDetails(string title);
}