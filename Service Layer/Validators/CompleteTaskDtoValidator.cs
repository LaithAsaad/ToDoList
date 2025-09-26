using FluentValidation;
using Service_Layer.Data_Transfer_Objects;

public class CompleteTaskDtoValidator : AbstractValidator<CompleteTaskDto>
{
    public CompleteTaskDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required");
    }
}
