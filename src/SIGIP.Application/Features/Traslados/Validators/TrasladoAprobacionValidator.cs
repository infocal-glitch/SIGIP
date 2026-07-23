using FluentValidation;
using SIGIP.Application.Features.Traslados.Dtos;

namespace SIGIP.Application.Features.Traslados.Validators;

public class TrasladoAprobacionValidator : AbstractValidator<TrasladoAprobacionDto>
{
    public TrasladoAprobacionValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.AprobadoPor).NotEmpty().WithMessage("Debe indicar quién aprueba o rechaza el traslado.");
        RuleFor(x => x.Comentario).NotEmpty().When(x => !x.Aprobar)
            .WithMessage("Debe indicar el motivo del rechazo.");
    }
}
