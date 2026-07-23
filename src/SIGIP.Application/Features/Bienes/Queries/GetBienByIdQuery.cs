using AutoMapper;
using MediatR;
using SIGIP.Application.Common.Exceptions;
using SIGIP.Application.Features.Bienes.Dtos;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Application.Features.Bienes.Queries;

public record GetBienByIdQuery(Guid Id) : IRequest<BienDto>;

public class GetBienByIdQueryHandler : IRequestHandler<GetBienByIdQuery, BienDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetBienByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BienDto> Handle(GetBienByIdQuery request, CancellationToken ct)
    {
        var bien = await _uow.Bienes.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Bien), request.Id);

        return _mapper.Map<BienDto>(bien);
    }
}
