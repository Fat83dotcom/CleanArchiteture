using AutoMapper;

namespace Application.UseCases.User.Create;

public class CreateUserMapper : Profile
{
    public CreateUserMapper()
    {
        CreateMap<CreateUserRequest, Domain.Entities.User>();
        CreateMap<Domain.Entities.User, CreateUserResponse>();
    }
}