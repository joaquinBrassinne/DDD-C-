using beer.application.Commands;
using beer.application.Common;
using beer.domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using beer.application.Interfaces;

namespace beer.application.Handlers
{
    public class CreateBeerCommandHandler : IRequestHandler<CreateBeerCommand, Result<int>>
    {
        private readonly IRepository<Beer> _repository;
        private readonly ILogger<CreateBeerCommandHandler> _logger;

        public CreateBeerCommandHandler(IRepository<Beer> repository, ILogger<CreateBeerCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public Task<Result<int>> Handle(CreateBeerCommand request, CancellationToken cancellationToken)
        {

            _logger.LogInformation("Starting beer creation");

            try
            {
                var beer = new Beer(id: 0,name: request.Name,alcoholContent: request.AlcoholContent,clientID: request.IdClient);

                _repository.Add(beer);

                _logger.LogInformation("Beer created successfully with ID: {BeerId}", beer.Id);
                return Task.FromResult(Result<int>.Success(beer.Id));

            }
            catch (Exception e){ 
                _logger.LogError(e, "Error occurred while creating beer");
                return Task.FromResult(Result<int>.Fail("An error occurred while creating the beer."));
            }
            
        }
    }
}

