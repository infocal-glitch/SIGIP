using FluentValidation;
using SIGIP.Application.Features.Bajas.Dtos;

namespace SIGIP.Application.Features.Bajas.Validators;

public class BajaCreateValidator : AbstractValidator<BajaCreateDto>
{
    public BajaCreateValidator()
    {
        RuleFor(x => x.BienId).NotEmpty().WithMessage("Debe seleccionar el bien a dar de baja.");
        RuleFor(x => x.SolicitadoPor).NotEmpty().WithMessage("Debe indicar quién solicita la baja.");
        RuleFor(x => x.Justificacion).NotEmpty().WithMessage("Debe justificar el motivo de la baja.").MaximumLength(500);
    }
}
