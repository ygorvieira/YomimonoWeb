using Moq;
using Shouldly;
using Yomimono.Application.Books.Common;
using Yomimono.Application.Books.Handlers;
using Yomimono.Application.Books.Queries;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class GetBookByIdQueryHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IBookRepository> _repositoryMock;
    private readonly GetBookByIdQueryHandler _handler;

    public GetBookByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IBookRepository>();
        _handler = new GetBookByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingBook_ShouldReturnValidResult()
    {
        var authorId = Guid.NewGuid();
        var genreId = Guid.NewGuid();
        var genre = Genre.Create("Romance");
        var (author, _) = Author.Create("Machado de Assis");

        var (book, _) = Book.Create(UserId, 
            "Dom Casmurro", [authorId],
            1899, "Garnier", [genreId], 256, null, null, null, false
        );
        book!.Genres.Add(new BookGenre(book.Id, genreId));
        foreach (var ba in book.BookAuthors)
            ba.GetType().GetProperty("Author")!.SetValue(ba, author);
        foreach (var bg in book.Genres)
            bg.GetType().GetProperty("Genre")!.SetValue(bg, genre);

        _repositoryMock.Setup(r => r.GetByIdAsync(book.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);

        var result = await _handler.Handle(new GetBookByIdQuery(book.Id, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Id.ShouldBe(book.Id);
    }

    [Fact]
    public async Task Handle_NonExistingBook_ShouldReturnInvalidResult()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Book?)null);

        var result = await _handler.Handle(new GetBookByIdQuery(Guid.NewGuid(), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_BookOfAnotherUser_ShouldReturnNotFound()
    {
        var (book, _) = Book.Create(UserId, "Title", [Guid.NewGuid()], 2000, "Pub", [Guid.NewGuid()], 100, null, null, null, false);
        _repositoryMock.Setup(r => r.GetByIdAsync(book!.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);

        var result = await _handler.Handle(new GetBookByIdQuery(book!.Id, Guid.NewGuid()), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }
}
