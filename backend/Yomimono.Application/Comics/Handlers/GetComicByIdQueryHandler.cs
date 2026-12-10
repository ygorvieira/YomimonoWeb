using MediatR;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Queries;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Handlers;

public class GetComicByIdQueryHandler(IComicRepository repository)
    : IRequestHandler<GetComicByIdQuery, Result<ComicDto>>
{
    public async Task<Result<ComicDto>> Handle(GetComicByIdQuery request, CancellationToken cancellationToken)
    {
        var comic = await repository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        return comic is null
            ? Result<ComicDto>.NotFound(ComicMessages.NotFound)
            : Result<ComicDto>.Success(ComicMapper.ToDto(comic));
    }
}
