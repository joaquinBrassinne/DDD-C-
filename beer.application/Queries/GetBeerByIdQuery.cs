using beer.application.Common;
using beer.domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Queries
{
    public record GetBeerByIdQuery(int id) : IRequest<Result<Beer>>
    {
    }
}
