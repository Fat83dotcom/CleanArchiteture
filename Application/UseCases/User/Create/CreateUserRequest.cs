using MediatR;

namespace Application.UseCases.User.Create;

public sealed record CreateUserRequest(string email, string name) : IRequest<CreateUserResponse>;
