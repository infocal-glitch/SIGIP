using FluentValidation;
using SIGIP.Application.Features.Bienes.Dtos;

namespace SIGIP.Application.Features.Bienes.Validators;

public class BienCreateValidator : AbstractValidator<BienCreateDto>
{
    public BienCreateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre del bien es obligatorio.").MaximumLength(250);
        RuleFor(x => x.CategoriaId).NotEmpty().WithMessage("Debe seleccionar una categoría.");
        RuleFor(x => x.TipoBienId).NotEmpty().WithMessage("Debe seleccionar un tipo de bien.");
        RuleFor(x => x.EstadoId).NotEmpty().WithMessage("Debe seleccionar un estado.");
        RuleFor(x => x.AreaId).NotEmpty().WithMessage("Debe seleccionar el área a la que pertenece el bien.");
        RuleFor(x => x.InstitucionId).NotEmpty().WithMessage("Debe seleccionar la institución.");
        RuleFor(x => x.ValorAdquisicion)
            .GreaterThanOrEqualTo(0).When(x => x.ValorAdquisicion.HasValue)
            .WithMessage("El valor de adquisición no puede ser negativo.");
        RuleFor(x => x.FotoUrl)
            .Must(url => url == null || url.StartsWith("/uploads/") || url.StartsWith("http"))
            .WithMessage("La URL de la fotografía no es válida.");
    }
}
