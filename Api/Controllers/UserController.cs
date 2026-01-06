using Application.UseCases.User.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserRequest request, CancellationToken cancellationToken
    )
    {
        try
        {
            var result = await mediator.Send(request, cancellationToken);
            return Ok(result);
        }
        catch (ValidationException e)
        {
            return BadRequest(e.Message);
        }
        
    }
}