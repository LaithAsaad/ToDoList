using FluentValidation;
using Service_Layer.Data_Transfer_Objects;

public class CategoryDtoValidator : AbstractValidator<CategoryDto>
{
    public CategoryDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Category name is required");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required");
    }
}
