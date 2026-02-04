using beer.application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace beer.api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IMediator _mediator;


        public ClientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClient(CreateClientCommand command)
        {

            var result = await _mediator.Send(command);

            if (!result.isSuccess)
            {
                return BadRequest(result.errorMessage);
            }

            Console.WriteLine($"Client created with ID: {result.Data}");

            return Ok(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClients()
        {
            var query = new beer.application.Queries.GetAllClientsQuery();
            var result = await _mediator.Send(query);
            if (!result.isSuccess)
            {
                return BadRequest(result.errorMessage);
            }
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var query = new beer.application.Queries.GetClientsByIdQuery(id);
            var result = await _mediator.Send(query);
            if (!result.isSuccess)
            {
                return NotFound(result.errorMessage);
            }
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var result = await _mediator.Send(new DeleteClientCommand(id));
            
            if (!result.isSuccess)
            {
                return NotFound(result.errorMessage);
            }
            
            return NoContent();
        }

    }
}
