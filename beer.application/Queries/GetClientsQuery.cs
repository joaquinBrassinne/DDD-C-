using beer.application.Common;
using beer.domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace beer.application.Queries
{
    public record GetAllClientsQuery() : IRequest<Result<IEnumerable<Client>>>;
}
