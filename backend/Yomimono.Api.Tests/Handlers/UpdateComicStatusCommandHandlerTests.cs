using System.Net;
using Moq;
using Shouldly;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Handlers;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class UpdateComicStatusCommandHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _repositoryMock = new();
    private readonly UpdateComicStatusCommandHandler _handler;

    public UpdateComicStatusCommandHandlerTests()
    {
        _handler = new UpdateComicStatusCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_StandaloneComic_ShouldUpdateStatus()
    {
        var comic = ComicTestData.Standalone(UserId);
        _repositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(
            new UpdateComicStatusCommand(comic.Id, new UpdateComicStatusDto("Lendo", true), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.ReadingStatus.ShouldBe("Lendo");
        result.Data.IsLiked.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_BookEdition_ShouldSetOwnStatusWithoutChangingBook()
    {
        var edition = ComicTestData.FromBook(UserId);
        _repositoryMock.Setup(r => r.GetByIdAsync(edition.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(edition);

        var result = await _handler.Handle(
            new UpdateComicStatusCommand(edition.Id, new UpdateComicStatusDto("Lendo", false), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.ReadingStatus.ShouldBe("Lendo");
        result.Data.IsLiked.ShouldBeFalse();
        edition.Book!.ReadingStatus.ShouldBe("Lido");
        edition.Book.IsLiked.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_NonExistingComic_ShouldReturnNotFound()
    {
        var result = await _handler.Handle(
            new UpdateComicStatusCommand(Guid.NewGuid(), new UpdateComicStatusDto("Lendo", null), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
