using MediatR;

namespace Application.UseCases.User.Dtos;

public sealed record CreateUserRequest(string email, string name) : IRequest<CreateUserResponse>;
