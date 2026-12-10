using Yomimono.Domain.Common;

namespace Yomimono.Domain.Entities;

/// <summary>
/// Uma HQ. Pode ser uma edição contida em um encadernado (<see cref="BookId"/> preenchido, dados herdados
/// do livro) ou uma HQ avulsa (<see cref="BookId"/> nulo, com dono e dados próprios).
/// </summary>
public class BookEdition : BaseEntity
{
    public Guid? BookId { get; private set; }
    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = null!;
    public int Number { get; private set; }
    public int? PublicationYear { get; private set; }
    public string? Publisher { get; private set; }
    public string? Description { get; private set; }
    public int? PageCount { get; private set; }
    public string? CoverUrl { get; private set; }
    public string? ReadingStatus { get; private set; }
    public bool IsLiked { get; private set; }
    public bool IsDigital { get; private set; }
    public Book? Book { get; private set; }
    public ICollection<BookEditionAuthor> Authors { get; private set; } = [];
    public ICollection<BookEditionGenre> Genres { get; private set; } = [];

    public bool IsStandalone => BookId is null;

    private BookEdition() { }

    public BookEdition(Book book, string name, int number)
    {
        Id = Guid.NewGuid();
        BookId = book.Id;
        Book = book;
        Name = name;
        Number = number;
    }

    public static (BookEdition? edition, string? error) CreateStandalone(
        Guid userId,
        string name, int number, IEnumerable<Guid> authorIds,
        int publicationYear, string publisher, IEnumerable<Guid> genreIds,
        int? pageCount, string? description, string? coverUrl,
        string? readingStatus = null, bool isLiked = false,
        IEnumerable<Guid>? organizerIds = null, bool isDigital = false)
    {
        if (userId == Guid.Empty)
            return (null, "A HQ deve pertencer a um usuário.");
        if (string.IsNullOrWhiteSpace(name))
            return (null, "O campo nome é obrigatório.");
        if (!authorIds.Any() && (organizerIds is null || !organizerIds.Any()))
            return (null, "É necessário selecionar pelo menos um autor ou organizador.");
        if (string.IsNullOrWhiteSpace(publisher))
            return (null, "O campo editora é obrigatório.");
        if (!genreIds.Any())
            return (null, "É necessário selecionar pelo menos um gênero.");

        var edition = new BookEdition
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var error = edition.UpdateDetails(
            name, number, authorIds, publicationYear, publisher, genreIds,
            pageCount, description, coverUrl, readingStatus, isLiked, organizerIds, isDigital);

        return error is null ? (edition, null) : (null, error);
    }

    public string? UpdateDetails(
        string? name, int? number, IEnumerable<Guid>? authorIds,
        int? publicationYear, string? publisher, IEnumerable<Guid>? genreIds,
        int? pageCount, string? description, string? coverUrl,
        string? readingStatus, bool? isLiked,
        IEnumerable<Guid>? organizerIds = null, bool? isDigital = null)
    {
        if (name is not null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "O campo nome é obrigatório.";
            if (name.Length > 200)
                return "O nome da edição deve ter no máximo 200 caracteres.";
        }
        if (number is <= 0)
            return "O número da edição deve ser maior que zero.";
        if (publisher is not null)
        {
            if (string.IsNullOrWhiteSpace(publisher))
                return "O campo editora é obrigatório.";
            if (publisher.Length > 150)
                return "A editora deve ter no máximo 150 caracteres.";
        }
        if (publicationYear is < 1000 || publicationYear > DateTime.UtcNow.Year)
            return $"O ano de publicação deve estar entre 1000 e {DateTime.UtcNow.Year}.";
        if (pageCount is <= 0)
            return "O número de páginas deve ser maior que zero.";
        if (readingStatus is not null && readingStatus.Length > 20)
            return "O status de leitura deve ter no máximo 20 caracteres.";
        if (genreIds is not null && !genreIds.Any())
            return "É necessário selecionar pelo menos um gênero.";
        if ((authorIds is not null || organizerIds is not null)
            && !(authorIds?.Any() ?? false) && !(organizerIds?.Any() ?? false))
            return "É necessário selecionar pelo menos um autor ou organizador.";

        if (name is not null) Name = name;
        if (number.HasValue) Number = number.Value;
        if (publisher is not null) Publisher = publisher;
        if (publicationYear.HasValue) PublicationYear = publicationYear.Value;
        if (pageCount.HasValue) PageCount = pageCount.Value;
        if (description is not null) Description = description;
        if (coverUrl is not null) CoverUrl = coverUrl;
        if (readingStatus is not null) ReadingStatus = readingStatus;
        if (isLiked.HasValue) IsLiked = isLiked.Value;
        if (isDigital.HasValue) IsDigital = isDigital.Value;

        if (authorIds is not null || organizerIds is not null)
        {
            Authors.Clear();
            foreach (var authorId in authorIds ?? [])
                Authors.Add(new BookEditionAuthor(Id, authorId, "Author"));
            foreach (var organizerId in organizerIds ?? [])
                Authors.Add(new BookEditionAuthor(Id, organizerId, "Organizer"));
        }

        if (genreIds is not null)
        {
            Genres.Clear();
            foreach (var genreId in genreIds)
                Genres.Add(new BookEditionGenre(Id, genreId));
        }

        UpdatedAt = DateTime.UtcNow;
        return null;
    }

    public void UpdateStatus(string? readingStatus, bool? isLiked)
    {
        if (readingStatus is not null)
            ReadingStatus = readingStatus;
        if (isLiked.HasValue)
            IsLiked = isLiked.Value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        DeletedAt = DateTime.UtcNow;
    }
}
