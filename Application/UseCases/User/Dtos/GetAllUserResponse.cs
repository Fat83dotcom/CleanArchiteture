namespace Application.UseCases.User.Dtos;

public sealed record GetAllUserResponse
{
    Guid Id { get; init; }
    
    string Name { get; init; }
    
    string Email { get; init; }
}