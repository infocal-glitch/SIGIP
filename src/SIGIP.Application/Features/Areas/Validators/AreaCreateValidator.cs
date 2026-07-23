using FluentValidation;
using SIGIP.Application.Features.Areas.Dtos;

namespace SIGIP.Application.Features.Areas.Validators;

public class AreaCreateValidator : AbstractValidator<AreaCreateDto>
{
    public AreaCreateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre del área es obligatorio.").MaximumLength(150);
        RuleFor(x => x.SedeId).NotEmpty().WithMessage("Debe seleccionar una sede.");
    }
}
