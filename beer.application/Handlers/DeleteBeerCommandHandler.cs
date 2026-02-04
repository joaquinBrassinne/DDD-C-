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
    public class DeleteBeerCommandHandler : IRequestHandler<DeleteBeerCommand, Result<bool>>
    {
        private readonly IRepository<Beer> _beerRepository;
        public DeleteBeerCommandHandler(IRepository<Beer> beerRepository) {
            _beerRepository = beerRepository;
        }

        public async Task<Result<bool>> Handle(DeleteBeerCommand request, CancellationToken cancellationToken) { 
        
            var deleted = await _beerRepository.DeleteAsync(request.Id);

            if (!deleted) { 
                return Result<bool>.Fail("Beer not found.");
            }

            return Result<bool>.Success(true);
        }
    }
}
