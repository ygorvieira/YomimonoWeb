namespace Yomimono.Domain.Entities;

public class BookEditionGenre
{
    public Guid BookEditionId { get; private set; }
    public Guid GenreId { get; private set; }
    public BookEdition BookEdition { get; private set; } = null!;
    public Genre Genre { get; private set; } = null!;

    private BookEditionGenre() { }

    public BookEditionGenre(Guid bookEditionId, Guid genreId)
    {
        BookEditionId = bookEditionId;
        GenreId = genreId;
    }
}
