
using beer.domain.Entities;

namespace beer.application.Interfaces;
public interface IRepository<T>
{        
    void Add(T model);  
    IEnumerable<T> GetAll();

    T? GetById(int id);

    Task<bool> DeleteAsync(int id);
}
