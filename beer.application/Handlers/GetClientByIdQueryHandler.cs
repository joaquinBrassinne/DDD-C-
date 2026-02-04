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
    public class GetClientByIdQueryHandler : IRequestHandler<GetClientsByIdQuery, Result<Client>>
    {

        private readonly IRepository<Client> _clientRepository;

        public GetClientByIdQueryHandler(IRepository<Client> clientRepository)
        {
            _clientRepository = clientRepository;
        }
        public Task<Result<Client>> Handle(GetClientsByIdQuery request, CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                var client = _clientRepository.GetById(request.id);
                if (client != null)
                {
                   return Result<Client>.Success(client);
                }
                return Result<Client>.Fail("Client not found");
            });
        }
    }
}
