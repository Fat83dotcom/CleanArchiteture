namespace Application.UseCases.User.Dtos;

public sealed record CreateUserResponse
{
    public Guid Id { get; init; }
}