using Yomimono.Domain.Entities;

namespace Yomimono.Application.Comics.DTOs;

public static class ComicMapper
{
    /// <summary>Edições de encadernado herdam do livro autores, gêneros, editora, ano, capa, status e flags.</summary>
    public static ComicDto ToDto(BookEdition edition)
    {
        if (edition.IsStandalone)
        {
            var authors = edition.Authors.Where(a => a.Role == "Author").ToArray();
            var organizers = edition.Authors.Where(a => a.Role == "Organizer").ToArray();
            return new ComicDto(
                edition.Id, edition.Name, edition.Number, ComicSources.Standalone, null, null,
                authors.Select(a => a.AuthorId).ToArray(), authors.Select(a => a.Author?.Name ?? "").ToArray(),
                organizers.Select(a => a.AuthorId).ToArray(), organizers.Select(a => a.Author?.Name ?? "").ToArray(),
                edition.PublicationYear, edition.Publisher,
                edition.Genres.Select(g => g.GenreId).ToArray(), edition.Genres.Select(g => g.Genre?.Name ?? "").ToArray(),
                edition.Description, edition.PageCount, edition.CoverUrl,
                edition.ReadingStatus, edition.IsLiked, edition.IsDigital,
                edition.CreatedAt, edition.UpdatedAt);
        }

        var book = edition.Book!;
        var bookAuthors = book.BookAuthors.Where(a => a.Role == "Author").ToArray();
        var bookOrganizers = book.BookAuthors.Where(a => a.Role == "Organizer").ToArray();
        return new ComicDto(
            edition.Id, edition.Name, edition.Number, ComicSources.Book, book.Id, book.Title,
            bookAuthors.Select(a => a.AuthorId).ToArray(), bookAuthors.Select(a => a.Author?.Name ?? "").ToArray(),
            bookOrganizers.Select(a => a.AuthorId).ToArray(), bookOrganizers.Select(a => a.Author?.Name ?? "").ToArray(),
            book.PublicationYear, book.Publisher,
            book.Genres.Select(g => g.GenreId).ToArray(), book.Genres.Select(g => g.Genre?.Name ?? "").ToArray(),
            null, null, book.CoverUrl,
            book.ReadingStatus, book.IsLiked, book.IsDigital,
            edition.CreatedAt, edition.UpdatedAt);
    }
}
