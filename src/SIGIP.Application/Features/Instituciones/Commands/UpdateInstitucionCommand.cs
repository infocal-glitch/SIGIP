using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Instituciones.Commands;

public record UpdateInstitucionCommand(InstitucionUpdateDto Data) : IRequest<Unit>;

public class UpdateInstitucionCommandHandler : IRequestHandler<UpdateInstitucionCommand, Unit>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateInstitucionCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateInstitucionCommand request, CancellationToken ct)
    {
        var entity = await _uow.Instituciones.GetByIdAsync(request.Data.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Institucion), request.Data.Id);

        _mapper.Map(request.Data, entity);
        entity.FechaModificacion = DateTime.UtcNow;

        _uow.Instituciones.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
