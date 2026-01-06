using Application.UseCases.User.Dtos;
using FluentValidation;

namespace Application.UseCases.User.Validators;

public sealed class UserValidator : AbstractValidator<CreateUserRequest>
{
    public UserValidator()
    {
        RuleFor(x => x.email).NotEmpty().MaximumLength(50).EmailAddress();
        RuleFor(x => x.name).NotEmpty().MaximumLength(50).MinimumLength(3);
    }
}