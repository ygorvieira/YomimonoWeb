using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

internal static class ComicTestData
{
    public static BookEdition Standalone(Guid userId, string name = "Sandman", int number = 1)
    {
        var (edition, error) = BookEdition.Create(
            userId, null, name, number, [Guid.NewGuid()], 1989, "DC Comics", [Guid.NewGuid()],
            32, null, null);
        if (error is not null)
            throw new InvalidOperationException(error);
        return edition!;
    }

    public static Book Book(Guid userId, string title = "Batman: Ano Um", bool isTradePaperback = true,
        params (string Name, int Number)[] editions)
    {
        var (book, error) = Domain.Entities.Book.Create(
            userId, title, [Guid.NewGuid()], 1987, "DC Comics", [Guid.NewGuid()],
            100, null, "http://capa", "Lido", true, null, isTradePaperback, editions);
        if (error is not null)
            throw new InvalidOperationException(error);
        return book!;
    }

    public static BookEdition FromBook(Guid userId, string bookTitle = "Batman: Ano Um", string name = "Batman", int number = 404) =>
        Book(userId, bookTitle, true, (name, number)).BookEditions.Single();
}
