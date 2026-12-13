namespace Yomimono.Application.Books.DTOs;

public record BookEditionDto(string Name, int Number, Guid? Id = null);

public record BookDto(
    Guid Id,
    string Title,
    Guid[] AuthorIds,
    string[] AuthorNames,
    Guid[] OrganizerIds,
    string[] OrganizerNames,
    int PublicationYear,
    string Publisher,
    Guid[] GenreIds,
    string[] GenreNames,
    string? Description,
    int? PageCount,
    string? CoverUrl,
    string? ReadingStatus,
    bool IsLiked,
    int ReReadCount,
    bool IsTradePaperback,
    BookEditionDto[] Editions,
    bool IsDigital,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string? Subtitle = null,
    int? Volume = null
);

public record CreateBookDto(
    string Title,
    Guid[] AuthorIds,
    int PublicationYear,
    string Publisher,
    Guid[] GenreIds,
    string? Description,
    int? PageCount,
    string? CoverUrl,
    string? ReadingStatus,
    bool IsLiked,
    Guid[]? OrganizerIds,
    bool IsTradePaperback = false,
    BookEditionDto[]? Editions = null,
    bool IsDigital = false,
    string? Subtitle = null,
    int? Volume = null
);

public record UpdateBookDto(
    string? Title,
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
    bool? IsTradePaperback = null,
    BookEditionDto[]? Editions = null,
    bool? IsDigital = null,
    string? Subtitle = null,
    int? Volume = null
);

public record UpdateBookStatusDto(
    string? ReadingStatus,
    bool? IsLiked
);
