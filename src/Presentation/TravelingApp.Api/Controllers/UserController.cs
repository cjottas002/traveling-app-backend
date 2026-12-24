using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelingApp.Application.Features.Users.Queries.ListUsers;
using TravelingApp.Domain.Constants;

namespace TravelingApp.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    [Route("api/[controller]/[action]")]
    public class UserController(IMediator mediator) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] ListUsersQuery request)
        {
            return Ok(await mediator.Send(request));
        }
    }
}
