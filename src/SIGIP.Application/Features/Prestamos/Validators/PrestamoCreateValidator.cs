using FluentValidation;
using SIGIP.Application.Features.Prestamos.Dtos;

namespace SIGIP.Application.Features.Prestamos.Validators;

public class PrestamoCreateValidator : AbstractValidator<PrestamoCreateDto>
{
    public PrestamoCreateValidator()
    {
        RuleFor(x => x.BienId).NotEmpty().WithMessage("Debe seleccionar el bien a prestar.");
        RuleFor(x => x.ResponsableId).NotEmpty().WithMessage("Debe seleccionar el responsable que recibe el préstamo.");
        RuleFor(x => x.Motivo).NotEmpty().WithMessage("El motivo del préstamo es obligatorio.").MaximumLength(300);
        RuleFor(x => x.DocumentoRespaldoUrl).NotEmpty()
            .WithMessage("Debe adjuntar un documento de respaldo (foto o PDF firmado) antes de registrar el préstamo.");
        RuleFor(x => x.FechaDevolucionEsperada).GreaterThan(DateTime.UtcNow.Date)
            .WithMessage("La fecha de devolución esperada debe ser posterior a hoy.");
    }
}
