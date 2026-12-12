using Yomimono.Domain.Entities;

namespace Yomimono.Application.Comics.DTOs;

public static class ComicMapper
{
    /// <summary>
    /// Valores efetivos da HQ: os próprios e, numa HQ de encadernado, os do livro onde a HQ não tem valor.
    /// Autores/organizadores e gêneros são herdados como conjunto; descrição e páginas não são herdadas.
    /// </summary>
    public static ComicDto ToDto(BookEdition edition)
    {
        var book = edition.IsStandalone ? null : edition.Book;

        var authorLinks = edition.Authors.Any() || book is null
            ? edition.Authors.Select(a => (a.AuthorId, a.Role, Name: a.Author?.Name))
            : book.BookAuthors.Select(a => (a.AuthorId, a.Role, Name: a.Author?.Name));
        var authors = authorLinks.Where(a => a.Role == "Author").ToArray();
        var organizers = authorLinks.Where(a => a.Role == "Organizer").ToArray();

        var genres = edition.Genres.Any() || book is null
            ? edition.Genres.Select(g => (g.GenreId, Name: g.Genre?.Name)).ToArray()
            : book.Genres.Select(g => (g.GenreId, Name: g.Genre?.Name)).ToArray();

        return new ComicDto(
            edition.Id, edition.Name, edition.Number,
            book is null ? ComicSources.Standalone : ComicSources.Book,
            book?.Id, book?.Title,
            authors.Select(a => a.AuthorId).ToArray(), authors.Select(a => a.Name ?? "").ToArray(),
            organizers.Select(a => a.AuthorId).ToArray(), organizers.Select(a => a.Name ?? "").ToArray(),
            edition.PublicationYear ?? book?.PublicationYear,
            edition.Publisher ?? book?.Publisher,
            genres.Select(g => g.GenreId).ToArray(), genres.Select(g => g.Name ?? "").ToArray(),
            edition.Description, edition.PageCount,
            edition.CoverUrl ?? book?.CoverUrl,
            edition.ReadingStatus ?? book?.ReadingStatus,
            edition.IsLiked ?? book?.IsLiked ?? false,
            edition.IsDigital ?? book?.IsDigital ?? false,
            edition.CreatedAt, edition.UpdatedAt);
    }
}
