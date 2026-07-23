using FluentValidation;
using SIGIP.Application.Features.LevantamientosFisicos.Dtos;

namespace SIGIP.Application.Features.LevantamientosFisicos.Validators;

public class IniciarLevantamientoValidator : AbstractValidator<IniciarLevantamientoDto>
{
    public IniciarLevantamientoValidator()
    {
        RuleFor(x => x.AreaId).NotEmpty().WithMessage("Debe seleccionar el área a auditar.");
        RuleFor(x => x.ResponsableAuditor).NotEmpty().WithMessage("Debe indicar quién realiza la auditoría.");
    }
}
