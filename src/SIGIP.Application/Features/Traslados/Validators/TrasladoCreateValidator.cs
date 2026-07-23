using FluentValidation;
using SIGIP.Application.Features.Traslados.Dtos;

namespace SIGIP.Application.Features.Traslados.Validators;

public class TrasladoCreateValidator : AbstractValidator<TrasladoCreateDto>
{
    public TrasladoCreateValidator()
    {
        RuleFor(x => x.BienId).NotEmpty().WithMessage("Debe seleccionar el bien a trasladar.");
        RuleFor(x => x.AreaDestinoId).NotEmpty().WithMessage("Debe seleccionar el área de destino.");
        RuleFor(x => x.SolicitadoPor).NotEmpty().WithMessage("Debe indicar quién solicita el traslado.");
    }
}
