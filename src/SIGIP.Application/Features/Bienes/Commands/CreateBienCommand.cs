using AutoMapper;
using MediatR;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bienes.Commands;

public record CreateBienCommand(BienCreateDto Data) : IRequest<Guid>;

/// <summary>
/// Alta de un bien. El código patrimonial se autogenera a partir del prefijo de la
/// Categoría (Categoria.CodigoPrefijo) + un correlativo, garantizando unicidad
/// sin que el usuario tenga que digitarlo manualmente.
/// </summary>
public class CreateBienCommandHandler : IRequestHandler<CreateBienCommand, Guid>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateBienCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateBienCommand request, CancellationToken ct)
    {
        var entity = _mapper.Map<Bien>(request.Data);
        entity.Codigo = await GenerarCodigoAsync(request.Data.CategoriaId, ct);

        await _uow.Bienes.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.Id;
    }

    private async Task<string> GenerarCodigoAsync(Guid categoriaId, CancellationToken ct)
    {
        var categoria = await _uow.Categorias.GetByIdAsync(categoriaId, ct);
        var prefijo = string.IsNullOrWhiteSpace(categoria?.CodigoPrefijo) ? "BIEN" : categoria!.CodigoPrefijo!.TrimEnd('-');

        var existentes = await _uow.Bienes.FindAsync(b => b.CategoriaId == categoriaId, ct);
        var correlativo = existentes.Count + 1;

        return $"{prefijo}-{correlativo:D5}";
    }
}
