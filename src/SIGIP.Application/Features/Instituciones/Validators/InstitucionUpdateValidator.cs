using FluentValidation;
using SIGIP.Application.Features.Instituciones.Dtos;

namespace SIGIP.Application.Features.Instituciones.Validators;

public class InstitucionUpdateValidator : AbstractValidator<InstitucionUpdateDto>
{
    public InstitucionUpdateValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NombreCorto).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
