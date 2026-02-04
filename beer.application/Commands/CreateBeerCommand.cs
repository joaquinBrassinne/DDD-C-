
using beer.application.Common;
using beer.domain.Entities;
using MediatR;

namespace beer.application.Commands;

public record CreateBeerCommand(string Name, double AlcoholContent, int IdClient) : IRequest<Result<int>>;
