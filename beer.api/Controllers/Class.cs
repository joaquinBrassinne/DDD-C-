using beer.application.Commands;
using beer.application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace beer.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BeerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBeer(CreateBeerCommand command)
        {
            await _mediator.Send(command);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetBeers()
        {
            var beers = await _mediator.Send(new GetAllBeersQuery());
            return Ok(beers);
        }

    }
}
