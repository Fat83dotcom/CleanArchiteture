using Application.UseCases.User.Dtos;
using AutoMapper;
using Domain.Interfaces;
using MediatR;

namespace Application.UseCases.User.Create;

public sealed class CreateUserHandler(
    IUnitOfWork unitOfWork, IUserRepository userRepository, IMapper mapper    
) : IRequestHandler<CreateUserRequest, CreateUserResponse>
{
    public async Task<CreateUserResponse> Handle(
        CreateUserRequest request, CancellationToken cancellationToken
    )
    {
        var user = mapper.Map<Domain.Entities.User>(request);
        
        userRepository.Create(user);

        await unitOfWork.CommitAsync(cancellationToken);
        
        return mapper.Map<CreateUserResponse>(user);
    }
}