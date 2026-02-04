using beer.application.Commands;
using beer.application.Common;
using beer.application.Interfaces;
using beer.domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Handlers
{
    public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, Result<int>>
    {

        private IRepository<Client> _clientRepository;
        private ILogger<CreateClientCommandHandler> _logger;

        public CreateClientCommandHandler(IRepository<Client> clientRepository, ILogger<CreateClientCommandHandler> logger)
        {
            _logger = logger;
            _clientRepository = clientRepository;
        }

        public Task<Result<int>> Handle(CreateClientCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var client = new Client(request.name, request.lastName);

                _clientRepository.Add(client);

                return Task.FromResult(Result<int>.Success(client.Id));


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                return Task.FromResult(Result<int>.Fail(ex.Message));
            }
        }
    }
}
