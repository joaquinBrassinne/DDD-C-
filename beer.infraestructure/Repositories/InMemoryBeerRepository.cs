using beer.application.Interfaces;
using beer.domain.Entities;

namespace beer.infraestructure.Repositories
{
    public class InMemoryBeerRepository : IRepository<Beer>
    {
        private static readonly List<Beer> _beers = new();
        private static int _idCounter = 1;


        public void Add(Beer beer)
        {
            beer.Id = _idCounter++;
            _beers.Add(beer);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var beer = _beers.FirstOrDefault(b => b.Id == id);

            if (beer != null)
            {
                _beers.Remove(beer);
                return Task.FromResult(true);

            }

            return Task.FromResult(false);
        }

        public IEnumerable<Beer> GetAll()
        {
            return _beers;
        }

        public Beer? GetById(int id)
        {
            return _beers.Find(b => b.Id == id);
        }
    }
}
