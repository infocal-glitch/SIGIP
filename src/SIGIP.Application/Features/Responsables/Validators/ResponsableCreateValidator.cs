using FluentValidation;
using SIGIP.Application.Features.Responsables.Dtos;

namespace SIGIP.Application.Features.Responsables.Validators;

public class ResponsableCreateValidator : AbstractValidator<ResponsableCreateDto>
{
    public ResponsableCreateValidator()
    {
        RuleFor(x => x.Nombres).NotEmpty().WithMessage("El nombre del encargado es obligatorio.").MaximumLength(150);
        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("El apellido del encargado es obligatorio.").MaximumLength(150);
        RuleFor(x => x.AreaId).NotEmpty().WithMessage("Debe indicar a qué área pertenece el encargado.");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
