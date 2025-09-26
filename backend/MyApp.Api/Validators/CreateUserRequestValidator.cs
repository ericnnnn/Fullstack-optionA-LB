using FluentValidation;
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x=>x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x=>x.Age).InclusiveBetween(18,100);
        RuleFor(x=>x.Email).EmailAddress();
    }
}