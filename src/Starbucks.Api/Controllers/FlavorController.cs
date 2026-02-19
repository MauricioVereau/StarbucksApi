using Core.mediatOR.Contracts;
using Microsoft.AspNetCore.Mvc;
using static Starbucks.Application.Flavors.Queries.FlavorGet;

namespace Starbucks.Api.Controllers
{
    [Route("api/flavors")]
    [ApiController]
    public class FlavorController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var query = new Query();
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
    }
}
