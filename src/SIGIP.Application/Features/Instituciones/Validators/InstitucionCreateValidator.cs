using FluentValidation;
using SIGIP.Application.Features.Instituciones.Dtos;

namespace SIGIP.Application.Features.Instituciones.Validators;

public class InstitucionCreateValidator : AbstractValidator<InstitucionCreateDto>
{
    public InstitucionCreateValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la institución es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.NombreCorto)
            .NotEmpty().WithMessage("El nombre corto (sigla) es obligatorio.")
            .MaximumLength(20);

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("El correo electrónico no tiene un formato válido.");

        RuleFor(x => x.ColorPrimario)
            .Matches("^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$")
            .When(x => !string.IsNullOrWhiteSpace(x.ColorPrimario))
            .WithMessage("El color primario debe ser un código hexadecimal válido, ej. #0EA5E9.");
    }
}
