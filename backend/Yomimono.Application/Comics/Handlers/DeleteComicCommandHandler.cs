using MediatR;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Handlers;

public class DeleteComicCommandHandler(IComicRepository repository)
    : IRequestHandler<DeleteComicCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(DeleteComicCommand request, CancellationToken cancellationToken)
    {
        var comic = await repository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        if (comic is null)
            return Result<bool>.NotFound(ComicMessages.NotFound);
        if (!comic.IsStandalone)
            return Result<bool>.Failure(ComicMessages.BookEditionReadOnly);

        comic.Delete();
        await repository.UpdateAsync(comic, cancellationToken);
        return Result<bool>.Success(true, "HQ excluída com sucesso.");
    }
}
