using beer.application.Common;
using beer.application.Interfaces;
using beer.application.Queries;
using beer.domain.Entities;
using MediatR;


namespace beer.application.Handlers
{
    public class GetAllBeersQueryHandler:
        IRequestHandler<GetAllBeersQuery, Result<IEnumerable<Beer>>>
    {
        private readonly IRepository<Beer> _repository;

        public GetAllBeersQueryHandler(IRepository<Beer> repository)
        {
            _repository = repository;
        }

        public Task<Result<IEnumerable<Beer>>> Handle(
            GetAllBeersQuery request,
            CancellationToken cancellationToken)
        {
            var beers = _repository.GetAll();

            return Task.FromResult(Result<IEnumerable<Beer>>.Success(beers));
        }

    }
}
