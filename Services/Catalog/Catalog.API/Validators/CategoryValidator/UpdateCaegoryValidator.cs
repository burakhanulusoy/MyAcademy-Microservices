using Catalog.API.DTOs.CategoryDtos;
using FluentValidation;

namespace Catalog.API.Validators.CategoryValidator
{
    public class UpdateCaegoryValidator : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCaegoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori adı boş bırakılamaz")
                                 .MaximumLength(100).WithMessage("Kategori adı max 100 karakterli olabilir")
                                 .MinimumLength(2).WithMessage("Kategori adı min 2 karakterli olabilir");

        }
    }
}
