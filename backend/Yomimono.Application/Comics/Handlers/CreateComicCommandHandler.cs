using MediatR;
using Yomimono.Application.Authors.Common;
using Yomimono.Application.Books.Common;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Genres.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Application.Comics.Handlers;

public class CreateComicCommandHandler(
    IComicRepository comicRepository,
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    IGenreRepository genreRepository)
    : IRequestHandler<CreateComicCommand, Result<ComicDto>>
{
    public async Task<Result<ComicDto>> Handle(CreateComicCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Comic;
        var authorIds = dto.AuthorIds.Distinct().ToArray();
        var organizerIds = dto.OrganizerIds?.Distinct().ToArray() ?? [];
        var genreIds = dto.GenreIds.Distinct().ToArray();

        Book? book = null;
        if (dto.BookId is Guid bookId)
        {
            book = await bookRepository.GetByIdAsync(bookId, request.UserId, cancellationToken);
            if (book is null)
                return Result<ComicDto>.Failure(ComicMessages.BookNotFound);
        }

        var referenceError = await ComicReferenceValidator.ValidateAsync(
            authorRepository, genreRepository, authorIds, organizerIds, genreIds, cancellationToken);
        if (referenceError is not null)
            return Result<ComicDto>.Failure(referenceError);

        var (comic, error) = BookEdition.Create(
            request.UserId, book, dto.Name, dto.Number, authorIds,
            dto.PublicationYear, dto.Publisher, genreIds,
            dto.PageCount, dto.Description, dto.CoverUrl,
            dto.ReadingStatus, dto.IsLiked, organizerIds, dto.IsDigital);
        if (error is not null)
            return Result<ComicDto>.Failure(error);

        await comicRepository.AddAsync(comic!, cancellationToken);
        var saved = await comicRepository.GetByIdAsync(comic!.Id, request.UserId, cancellationToken) ?? comic;
        return Result<ComicDto>.Created(ComicMapper.ToDto(saved), "HQ cadastrada com sucesso.");
    }
}
