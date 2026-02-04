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
    public class GetBeerByIdQueryHandler:IRequestHandler<GetBeerByIdQuery, Result<Beer>>
    {

        private readonly IRepository<Beer> _beerRepository;

        public GetBeerByIdQueryHandler(IRepository<Beer> beerRepository)
        {
            _beerRepository = beerRepository;
        }

        public Task<Result<Beer>> Handle(GetBeerByIdQuery request, CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                var beer = _beerRepository.GetById(request.id);
                if (beer != null)
                {
                   return Result<Beer>.Success(beer);
                }
                return Result<Beer>.Fail("Beer not found");
            });
        }

    }
}
