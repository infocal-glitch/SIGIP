using FluentValidation;
using SIGIP.Application.Features.Sedes.Dtos;

namespace SIGIP.Application.Features.Sedes.Validators;

public class SedeUpdateValidator : AbstractValidator<SedeUpdateDto>
{
    public SedeUpdateValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InstitucionId).NotEmpty();
    }
}
