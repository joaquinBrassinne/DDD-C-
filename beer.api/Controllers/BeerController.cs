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

            var result = await _mediator.Send(command);

            if (!result.isSuccess)
            {
                return BadRequest(result.errorMessage);
            }
            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetBeers()
        {
            var result = await _mediator.Send(new GetAllBeersQuery());

            if (!result.isSuccess)
            {
                return BadRequest(result.errorMessage);
            }

            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBeerById(int id)
        {
            var result = await _mediator.Send(new GetBeerByIdQuery(id));
            if (!result.isSuccess)
            {
                return NotFound(result.errorMessage);
            }
            return Ok(result.Data);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeer(int id)
        {
            var result = await _mediator.Send(new DeleteBeerCommand(id));
            if (!result.isSuccess)
            {
                return NotFound(result.errorMessage);
            }
            return Ok();
        }

    }
}
