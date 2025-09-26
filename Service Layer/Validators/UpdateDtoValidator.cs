using FluentValidation;
using Service_Layer.Data_Transfer_Objects;

public class UpdateDtoValidator : AbstractValidator<UpdateDto>
{
    public UpdateDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid email is required");
        RuleFor(x => x.Password)
            .MinimumLength(5).When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Password must be at least 5 characters if provided");
    }
}
