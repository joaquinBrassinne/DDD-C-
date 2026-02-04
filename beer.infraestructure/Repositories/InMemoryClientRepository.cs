using beer.application.Interfaces;
using beer.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.infraestructure.Repositories
{
    public class InMemoryClientRepository : IRepository<Client>
    {

        private static readonly List<Client> _clients = new();
        private static int _idCounter = 1;


        public void Add(Client model)
        {
            model.Id = _idCounter++;
            _clients.Add(model);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var client = _clients.FirstOrDefault(c => c.Id == id);

            if (client != null)
            {
                _clients.Remove(client);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public IEnumerable<Client> GetAll()
        {
            return _clients;
        }

        public Client? GetById(int id)
        {
            return _clients.Find(c => c.Id == id);
        }
    }
}
