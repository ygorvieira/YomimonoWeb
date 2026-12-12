namespace Yomimono.Application.Comics.DTOs;

public static class ComicSources
{
    public const string Standalone = "Standalone";
    public const string Book = "Book";

    public static bool IsValid(string? source) =>
        source is null or Standalone or Book;
}

public record ComicDto(
    Guid Id,
    string Name,
    int Number,
    string Source,
    Guid? BookId,
    string? BookTitle,
    Guid[] AuthorIds,
    string[] AuthorNames,
    Guid[] OrganizerIds,
    string[] OrganizerNames,
    int? PublicationYear,
    string? Publisher,
    Guid[] GenreIds,
    string[] GenreNames,
    string? Description,
    int? PageCount,
    string? CoverUrl,
    string? ReadingStatus,
    bool IsLiked,
    bool IsDigital,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateComicDto(
    string Name,
    int Number,
    Guid[] AuthorIds,
    int? PublicationYear,
    string? Publisher,
    Guid[] GenreIds,
    string? Description,
    int? PageCount,
    string? CoverUrl,
    string? ReadingStatus,
    bool IsLiked,
    Guid[]? OrganizerIds,
    bool IsDigital = false,
    Guid? BookId = null
);

public record UpdateComicDto(
    string? Name,
    int? Number,
    Guid[]? AuthorIds,
    int? PublicationYear,
    string? Publisher,
    Guid[]? GenreIds,
    string? Description,
    int? PageCount,
    string? CoverUrl,
    string? ReadingStatus,
    bool? IsLiked,
    Guid[]? OrganizerIds,
    bool? IsDigital = null,
    Guid? BookId = null,
    bool RemoveFromBook = false
);

public record UpdateComicStatusDto(
    string? ReadingStatus,
    bool? IsLiked
);
