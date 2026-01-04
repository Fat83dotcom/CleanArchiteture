using FluentValidation;

namespace Application.UseCases.User.Create;

public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.email).NotEmpty().MaximumLength(50).EmailAddress();
        RuleFor(x => x.name).NotEmpty().MaximumLength(50).MinimumLength(3);
    }
}