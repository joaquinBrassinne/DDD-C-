using beer.application.Commands;
using beer.application.Common;
using beer.application.Interfaces;
using beer.domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Handlers
{
    public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand, Result<bool>>
    {
        private readonly IRepository<Client> _clientRepository;

        public DeleteClientCommandHandler(IRepository<Client> clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<Result<bool>> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {

            var deleted = await _clientRepository.DeleteAsync(request.Id);

            if (deleted)
            {
                return Result<bool>.Success(true);
            }

            return Result<bool>.Fail("Client not found.");
        }

    }
}
