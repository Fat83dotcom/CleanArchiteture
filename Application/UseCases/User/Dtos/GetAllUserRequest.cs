using MediatR;

namespace Application.UseCases.User.Dtos;

public sealed record GetAllUserRequest : IRequest<List<GetAllUserResponse>>;
