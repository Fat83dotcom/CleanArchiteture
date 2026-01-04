using Application.UseCases.User.Create;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserApi(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserRequest request, CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(request, cancellationToken);
        return Ok(result);
    }
}