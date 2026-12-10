using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

internal static class ComicTestData
{
    public static BookEdition Standalone(Guid userId, string name = "Sandman", int number = 1)
    {
        var (edition, error) = BookEdition.CreateStandalone(
            userId, name, number, [Guid.NewGuid()], 1989, "DC Comics", [Guid.NewGuid()],
            32, null, null);
        if (error is not null)
            throw new InvalidOperationException(error);
        return edition!;
    }

    public static BookEdition FromBook(Guid userId, string bookTitle = "Batman: Ano Um", string name = "Batman", int number = 404)
    {
        var (book, error) = Book.Create(
            userId, bookTitle, [Guid.NewGuid()], 1987, "DC Comics", [Guid.NewGuid()],
            100, null, null, "Lido", true, null, true, [(name, number)]);
        if (error is not null)
            throw new InvalidOperationException(error);
        return book!.BookEditions.Single();
    }
}
