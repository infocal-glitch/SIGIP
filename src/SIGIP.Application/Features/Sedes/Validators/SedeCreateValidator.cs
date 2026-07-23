using FluentValidation;
using SIGIP.Application.Features.Sedes.Dtos;

namespace SIGIP.Application.Features.Sedes.Validators;

public class SedeCreateValidator : AbstractValidator<SedeCreateDto>
{
    public SedeCreateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre de la sede es obligatorio.").MaximumLength(150);
        RuleFor(x => x.InstitucionId).NotEmpty().WithMessage("Debe indicar a qué institución pertenece la sede.");
    }
}
