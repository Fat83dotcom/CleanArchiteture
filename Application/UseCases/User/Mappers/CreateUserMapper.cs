using Application.UseCases.User.Dtos;
using AutoMapper;

namespace Application.UseCases.User.Mappers;

public class CreateUserMapper : Profile
{
    public CreateUserMapper()
    {
        CreateMap<CreateUserRequest, Domain.Entities.User>();
        CreateMap<Domain.Entities.User, CreateUserResponse>();
    }
}