using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Instituciones.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Instituciones.Commands;

public record CreateInstitucionCommand(InstitucionCreateDto Data) : IRequest<Guid>;

public class CreateInstitucionCommandHandler : IRequestHandler<CreateInstitucionCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateInstitucionCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateInstitucionCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Institucion>(request.Data);
        await _uow.Instituciones.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }
}
