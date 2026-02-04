using beer.application.Common;
using beer.application.Interfaces;
using beer.application.Queries;
using beer.domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Handlers
{
    public class GetAllClientsQueryHandler : IRequestHandler<GetAllClientsQuery, Result<IEnumerable<Client>>>
    {
        private readonly IRepository<Client> _repository;
        public GetAllClientsQueryHandler(IRepository<Client> repository) {
            
            _repository = repository;

        }
        public Task<Result<IEnumerable<Client>>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result<IEnumerable<Client>>.Success(_repository.GetAll()));
        }
    }
}
