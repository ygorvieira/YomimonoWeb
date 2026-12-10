using MediatR;
using Yomimono.Application.Authors.Common;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Genres.Common;

namespace Yomimono.Application.Comics.Handlers;

public class UpdateComicCommandHandler(
    IComicRepository comicRepository,
    IAuthorRepository authorRepository,
    IGenreRepository genreRepository)
    : IRequestHandler<UpdateComicCommand, Result<ComicDto>>
{
    public async Task<Result<ComicDto>> Handle(UpdateComicCommand request, CancellationToken cancellationToken)
    {
        var comic = await comicRepository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        if (comic is null)
            return Result<ComicDto>.NotFound(ComicMessages.NotFound);
        if (!comic.IsStandalone)
            return Result<ComicDto>.Failure(ComicMessages.BookEditionReadOnly);

        var dto = request.Comic;
        var authorIds = dto.AuthorIds?.Distinct().ToArray();
        var organizerIds = dto.OrganizerIds?.Distinct().ToArray();
        var genreIds = dto.GenreIds?.Distinct().ToArray();

        var referenceError = await ComicReferenceValidator.ValidateAsync(
            authorRepository, genreRepository, authorIds, organizerIds, genreIds, cancellationToken);
        if (referenceError is not null)
            return Result<ComicDto>.Failure(referenceError);

        var error = comic.UpdateDetails(
            dto.Name, dto.Number, authorIds, dto.PublicationYear, dto.Publisher, genreIds,
            dto.PageCount, dto.Description, dto.CoverUrl, dto.ReadingStatus, dto.IsLiked,
            organizerIds, dto.IsDigital);
        if (error is not null)
            return Result<ComicDto>.Failure(error);

        await comicRepository.UpdateAsync(comic, cancellationToken);
        var saved = await comicRepository.GetByIdAsync(comic.Id, request.UserId, cancellationToken) ?? comic;
        return Result<ComicDto>.Success(ComicMapper.ToDto(saved), "HQ atualizada com sucesso.");
    }
}
