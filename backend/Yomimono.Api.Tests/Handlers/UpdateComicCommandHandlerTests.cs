using System.Net;
using Moq;
using Shouldly;
using Yomimono.Application.Authors.Common;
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
    private readonly Mock<IAuthorRepository> _authorRepositoryMock = new();
    private readonly Mock<IGenreRepository> _genreRepositoryMock = new();
    private readonly UpdateComicCommandHandler _handler;

    public UpdateComicCommandHandlerTests()
    {
        _handler = new UpdateComicCommandHandler(
            _comicRepositoryMock.Object, _authorRepositoryMock.Object, _genreRepositoryMock.Object);
    }

    private static UpdateComicDto Change(string? name = null, int? number = null, Guid[]? genreIds = null) =>
        new(name, number, null, null, null, genreIds, null, null, null, null, null, null);

    [Fact]
    public async Task Handle_StandaloneComic_ShouldUpdate()
    {
        var comic = ComicTestData.Standalone(UserId);
        _comicRepositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change("Sandman: Prelúdios", 2), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Name.ShouldBe("Sandman: Prelúdios");
        result.Data.Number.ShouldBe(2);
        _comicRepositoryMock.Verify(r => r.UpdateAsync(comic, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_BookEdition_ShouldReturnBadRequest()
    {
        var edition = ComicTestData.FromBook(UserId);
        _comicRepositoryMock.Setup(r => r.GetByIdAsync(edition.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(edition);

        var result = await _handler.Handle(
            new UpdateComicCommand(edition.Id, Change("Outro"), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        result.Messages.ShouldContain("Edições de encadernados devem ser alteradas pelo livro.");
        _comicRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<BookEdition>(), It.IsAny<CancellationToken>()), Times.Never);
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
        var comic = ComicTestData.Standalone(UserId);
        _comicRepositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(genreIds: [Guid.NewGuid()]), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_InvalidNumber_ShouldReturnInvalidResult()
    {
        var comic = ComicTestData.Standalone(UserId);
        _comicRepositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(
            new UpdateComicCommand(comic.Id, Change(number: 0), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }
}
