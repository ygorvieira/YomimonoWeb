using Yomimono.Domain.Common;

namespace Yomimono.Domain.Entities;

/// <summary>
/// Uma HQ. Pode estar contida em um encadernado (<see cref="BookId"/> preenchido) ou ser avulsa.
/// Toda HQ tem dados próprios; numa HQ de encadernado, os campos vazios herdam do livro.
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
    public bool? IsLiked { get; private set; }
    public bool? IsDigital { get; private set; }
    public Book? Book { get; private set; }
    public ICollection<BookEditionAuthor> Authors { get; private set; } = [];
    public ICollection<BookEditionGenre> Genres { get; private set; } = [];

    public bool IsStandalone => BookId is null;

    private BookEdition() { }

    /// <summary>Edição criada pelo formulário do livro: só nome e número, o resto herda do livro.</summary>
    public BookEdition(Book book, string name, int number)
    {
        Id = Guid.NewGuid();
        BookId = book.Id;
        Book = book;
        UserId = book.UserId;
        Name = name;
        Number = number;
    }

    /// <summary>
    /// Cria uma HQ pelo catálogo. Sem livro, exige os mesmos dados de um livro; com livro, só nome e número
    /// (o que vier vazio herda do livro) e o livro passa a ser encadernado.
    /// </summary>
    public static (BookEdition? edition, string? error) Create(
        Guid userId, Book? book,
        string name, int number, IEnumerable<Guid> authorIds,
        int? publicationYear, string? publisher, IEnumerable<Guid> genreIds,
        int? pageCount, string? description, string? coverUrl,
        string? readingStatus = null, bool isLiked = false,
        IEnumerable<Guid>? organizerIds = null, bool isDigital = false)
    {
        if (userId == Guid.Empty)
            return (null, "A HQ deve pertencer a um usuário.");
        if (string.IsNullOrWhiteSpace(name))
            return (null, "O campo nome é obrigatório.");

        var edition = new BookEdition { Id = Guid.NewGuid(), UserId = userId, CreatedAt = DateTime.UtcNow };

        if (book is null)
        {
            if (!authorIds.Any() && (organizerIds is null || !organizerIds.Any()))
                return (null, "É necessário selecionar pelo menos um autor ou organizador.");
            if (string.IsNullOrWhiteSpace(publisher))
                return (null, "O campo editora é obrigatório.");
            if (!genreIds.Any())
                return (null, "É necessário selecionar pelo menos um gênero.");
            if (publicationYear is null)
                return (null, "O campo ano de publicação é obrigatório.");
        }
        else
        {
            edition.LinkToBook(book);
        }

        // Com livro, flags falsas ficam vazias para herdar do livro.
        var error = edition.UpdateDetails(
            name, number, authorIds, publicationYear, publisher, genreIds,
            pageCount, description, coverUrl, readingStatus,
            book is null || isLiked ? isLiked : null,
            organizerIds,
            book is null || isDigital ? isDigital : null);

        return error is null ? (edition, null) : (null, error);
    }

    public string? UpdateDetails(
        string? name, int? number, IEnumerable<Guid>? authorIds,
        int? publicationYear, string? publisher, IEnumerable<Guid>? genreIds,
        int? pageCount, string? description, string? coverUrl,
        string? readingStatus, bool? isLiked,
        IEnumerable<Guid>? organizerIds = null, bool? isDigital = null)
    {
        // Numa HQ de encadernado, lista vazia ou editora em branco significam "herdar do livro".
        var inheritsFromBook = !IsStandalone;
        var replacesAuthors = authorIds is not null || organizerIds is not null;
        var hasAuthors = (authorIds?.Any() ?? false) || (organizerIds?.Any() ?? false);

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
            if (string.IsNullOrWhiteSpace(publisher) && !inheritsFromBook)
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
        if (genreIds is not null && !genreIds.Any() && !inheritsFromBook)
            return "É necessário selecionar pelo menos um gênero.";
        if (replacesAuthors && !hasAuthors && !inheritsFromBook)
            return "É necessário selecionar pelo menos um autor ou organizador.";

        if (name is not null) Name = name;
        if (number.HasValue) Number = number.Value;
        if (publisher is not null) Publisher = string.IsNullOrWhiteSpace(publisher) ? null : publisher;
        if (publicationYear.HasValue) PublicationYear = publicationYear.Value;
        if (pageCount.HasValue) PageCount = pageCount.Value;
        if (description is not null) Description = description;
        if (coverUrl is not null) CoverUrl = coverUrl;
        if (readingStatus is not null) ReadingStatus = readingStatus;
        if (isLiked.HasValue) IsLiked = isLiked.Value;
        if (isDigital.HasValue) IsDigital = isDigital.Value;

        if (replacesAuthors)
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

    /// <summary>Associa a HQ a um livro (ou troca de livro); o livro passa a ser encadernado.</summary>
    public void LinkToBook(Book book)
    {
        BookId = book.Id;
        Book = book;
        UserId ??= book.UserId;
        book.MarkAsTradePaperback();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Desvincula a HQ do livro, copiando para ela os dados que herdava, e a torna avulsa.</summary>
    public void RemoveFromBook()
    {
        if (Book is null)
            return;

        if (!Authors.Any())
            foreach (var author in Book.BookAuthors)
                Authors.Add(new BookEditionAuthor(Id, author.AuthorId, author.Role));
        if (!Genres.Any())
            foreach (var genre in Book.Genres)
                Genres.Add(new BookEditionGenre(Id, genre.GenreId));

        PublicationYear ??= Book.PublicationYear;
        Publisher ??= Book.Publisher;
        CoverUrl ??= Book.CoverUrl;
        ReadingStatus ??= Book.ReadingStatus;
        IsLiked ??= Book.IsLiked;
        IsDigital ??= Book.IsDigital;
        UserId ??= Book.UserId;

        BookId = null;
        Book = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Renomeia/renumera a edição a partir do formulário do livro, preservando os demais dados.</summary>
    internal void Rename(string name, int number)
    {
        if (Name == name && Number == number)
            return;
        Name = name;
        Number = number;
        UpdatedAt = DateTime.UtcNow;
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
