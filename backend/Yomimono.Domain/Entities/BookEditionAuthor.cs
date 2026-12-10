namespace Yomimono.Domain.Entities;

public class BookEditionAuthor
{
    public Guid BookEditionId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Role { get; private set; } = "Author";
    public BookEdition BookEdition { get; private set; } = null!;
    public Author Author { get; private set; } = null!;

    private BookEditionAuthor() { }

    public BookEditionAuthor(Guid bookEditionId, Guid authorId, string role = "Author")
    {
        BookEditionId = bookEditionId;
        AuthorId = authorId;
        Role = role;
    }
}
