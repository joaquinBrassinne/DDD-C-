using beer.application.Interfaces;
using beer.application.Queries;
using beer.domain.Entities;
using MediatR;


namespace beer.application.Handlers
{
    public class GetAllBeersHandler:IRequestHandler<GetAllBeersQuery, List<Beer>>
    {
        private readonly IBeerRepository _beerRepository;

        public GetAllBeersHandler(IBeerRepository beerRepository)
        {
            _beerRepository = beerRepository;
        }

        public Task<List<Beer>> Handle(GetAllBeersQuery request, CancellationToken cancellationToken)
        {
            
            return Task.FromResult(_beerRepository.GetAll());
        }


    }
}
