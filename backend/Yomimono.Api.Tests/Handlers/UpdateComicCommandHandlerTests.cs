using System.Net;
using Moq;
using Shouldly;
using Yomimono.Application.Authors.Common;
using Yomimono.Application.Books.Common;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Handlers;
using Yomimono.Application.Genres.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class UpdateComicCommandHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _comicRepositoryMock = new();
    private readonly Mock<IBookRepository> _bookRepositoryMock = new();
    private readonly Mock<IAuthorRepository> _authorRepositoryMock = new();
    private readonly Mock<IGenreRepository> _genreRepositoryMock = new();
    private readonly UpdateComicCommandHandler _handler;

    public UpdateComicCommandHandlerTests()
    {
        _handler = new UpdateComicCommandHandler(
            _comicRepositoryMock.Object, _bookRepositoryMock.Object,
            _authorRepositoryMock.Object, _genreRepositoryMock.Object);
    }

    private static UpdateComicDto Change(string? name = null, int? number = null, Guid[]? genreIds = null,
        string? publisher = null, Guid? bookId = null, bool removeFromBook = false) =>
        new(name, number, null, null, publisher, genreIds, null, null, null, null, null, null,
            BookId: bookId, RemoveFromBook: removeFromBook);

    private BookEdition Arrange(BookEdition comic)
    {
        _comicRepositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);
        return comic;
    }

    private Book ArrangeBook(Book book)
    {
        _bookRepositoryMock.Setup(r => r.GetByIdAsync(book.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);
        return book;
    }

    [Fact]
    public async Task Handle_StandaloneComic_ShouldUpdate()
    {
        var comic = Arrange(ComicTestData.Standalone(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change("Sandman: Prelúdios", 2), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Name.ShouldBe("Sandman: Prelúdios");
        result.Data.Number.ShouldBe(2);
        _comicRepositoryMock.Verify(r => r.UpdateAsync(comic, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_BookEdition_ShouldUpdateOwnDataAndKeepInheritingTheRest()
    {
        var edition = Arrange(ComicTestData.FromBook(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(edition.Id, Change("Batman Especial", 500, publisher: "Panini"), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Source.ShouldBe(ComicSources.Book);
        result.Data.Name.ShouldBe("Batman Especial");
        result.Data.Number.ShouldBe(500);
        result.Data.Publisher.ShouldBe("Panini");
        result.Data.PublicationYear.ShouldBe(1987);
        edition.Book!.Publisher.ShouldBe("DC Comics");
        _comicRepositoryMock.Verify(r => r.UpdateAsync(edition, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_LinkStandaloneToBook_ShouldMarkBookAsTradePaperback()
    {
        var comic = Arrange(ComicTestData.Standalone(UserId));
        var book = ArrangeBook(ComicTestData.Book(UserId, "Coletânea", isTradePaperback: false));

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(bookId: book.Id), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Source.ShouldBe(ComicSources.Book);
        result.Data.BookId.ShouldBe(book.Id);
        result.Data.BookTitle.ShouldBe("Coletânea");
        result.Data.Publisher.ShouldBe("DC Comics");
        book.IsTradePaperback.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_LinkToUnknownBook_ShouldReturnInvalidResult()
    {
        var comic = Arrange(ComicTestData.Standalone(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(bookId: Guid.NewGuid()), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.Messages.ShouldContain("Livro não encontrado.");
        comic.BookId.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_RemoveFromBook_ShouldCopyInheritedDataAndBecomeStandalone()
    {
        var edition = Arrange(ComicTestData.FromBook(UserId));
        var bookAuthorIds = edition.Book!.BookAuthors.Select(a => a.AuthorId).ToArray();

        var result = await _handler.Handle(
            new UpdateComicCommand(edition.Id, Change(removeFromBook: true), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Source.ShouldBe(ComicSources.Standalone);
        result.Data.BookId.ShouldBeNull();
        result.Data.Publisher.ShouldBe("DC Comics");
        result.Data.PublicationYear.ShouldBe(1987);
        result.Data.AuthorIds.ShouldBe(bookAuthorIds);
        result.Data.ReadingStatus.ShouldBe("Lido");
        result.Data.IsLiked.ShouldBeTrue();
        edition.UserId.ShouldBe(UserId);
    }

    [Fact]
    public async Task Handle_BookIdAndRemoveFromBookTogether_ShouldReturnInvalidResult()
    {
        var edition = Arrange(ComicTestData.FromBook(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(edition.Id, Change(bookId: Guid.NewGuid(), removeFromBook: true), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_NonExistingComic_ShouldReturnNotFound()
    {
        var result = await _handler.Handle(
            new UpdateComicCommand(Guid.NewGuid(), Change("X"), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_UnknownGenre_ShouldReturnInvalidResult()
    {
        var comic = Arrange(ComicTestData.Standalone(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(genreIds: [Guid.NewGuid()]), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_InvalidNumber_ShouldReturnInvalidResult()
    {
        var comic = Arrange(ComicTestData.Standalone(UserId));

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(number: 0), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }
}
