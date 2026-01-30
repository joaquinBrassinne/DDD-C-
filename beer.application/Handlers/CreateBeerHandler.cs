using beer.application.Commands;
using beer.application.Interfaces;
using beer.domain.Entities;
using MediatR;

namespace beer.application.Handlers
{
    public class CreateBeerHandler : IRequestHandler<CreateBeerCommand, Unit>
    {
        private readonly IBeerRepository _beerRepository;

        public CreateBeerHandler(IBeerRepository beerRepository)
        {
            _beerRepository = beerRepository;
        }

        public Task<Unit> Handle(CreateBeerCommand request, CancellationToken cancellationToken)
        {
            var beer = new Beer(
                id: new Random().Next(1, 1000),
                name: request.Name,
                alcoholContent: request.AlcoholContent
            );

            _beerRepository.Add(beer);
            return Task.FromResult(Unit.Value);
        }
    }
}

