using MediatR;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Handlers;

public class UpdateComicStatusCommandHandler(IComicRepository repository)
    : IRequestHandler<UpdateComicStatusCommand, Result<ComicDto>>
{
    public async Task<Result<ComicDto>> Handle(UpdateComicStatusCommand request, CancellationToken cancellationToken)
    {
        var comic = await repository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        if (comic is null)
            return Result<ComicDto>.NotFound(ComicMessages.NotFound);
        if (!comic.IsStandalone)
            return Result<ComicDto>.Failure(ComicMessages.BookEditionReadOnly);

        comic.UpdateStatus(request.Status.ReadingStatus, request.Status.IsLiked);
        await repository.UpdateAsync(comic, cancellationToken);
        return Result<ComicDto>.Success(ComicMapper.ToDto(comic), "Status atualizado com sucesso.");
    }
}
