namespace  Domain.Interfaces;
using Domain.Entities;

public interface IPriceRulesRepository
{
  Task<IEnumerable<PriceRule>> GetAllAsync();

    
}
