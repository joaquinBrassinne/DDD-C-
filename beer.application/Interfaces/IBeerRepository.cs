
using beer.domain.Entities;

namespace beer.application.Interfaces;
public interface IBeerRepository
{        
    void Add(Beer beer);  
    List<Beer> GetAll();
}
