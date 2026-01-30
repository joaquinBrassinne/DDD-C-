using beer.application.Interfaces;
using beer.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.infraestructure.Repositories
{
    public class InMemoryBeerRepository : IBeerRepository
    {
        private static readonly List<Beer> _beers = new();


        public void Add(Beer beer)
        {
            _beers.Add(beer);
        }

        public List<Beer> GetAll()
        {
            return _beers;
        }
    }
}
