using beer.domain.Entities;
using MediatR;


namespace beer.application.Queries
{
    public record GetAllBeersQuery() : IRequest<List<Beer>>;
}
