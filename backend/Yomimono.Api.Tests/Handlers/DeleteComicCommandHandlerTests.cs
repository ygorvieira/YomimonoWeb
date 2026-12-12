using System.Net;
using Moq;
using Shouldly;
using Yomimono.Application.Comics.Commands;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.Handlers;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class DeleteComicCommandHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _repositoryMock = new();
    private readonly DeleteComicCommandHandler _handler;

    public DeleteComicCommandHandlerTests()
    {
        _handler = new DeleteComicCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_StandaloneComic_ShouldSoftDelete()
    {
        var comic = ComicTestData.Standalone(UserId);
        _repositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(new DeleteComicCommand(comic.Id, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldBeTrue();
        comic.DeletedAt.ShouldNotBeNull();
        _repositoryMock.Verify(r => r.UpdateAsync(comic, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_BookEdition_ShouldSoftDelete()
    {
        var edition = ComicTestData.FromBook(UserId);
        _repositoryMock.Setup(r => r.GetByIdAsync(edition.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(edition);

        var result = await _handler.Handle(new DeleteComicCommand(edition.Id, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        edition.DeletedAt.ShouldNotBeNull();
        _repositoryMock.Verify(r => r.UpdateAsync(edition, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingComic_ShouldReturnNotFound()
    {
        var result = await _handler.Handle(new DeleteComicCommand(Guid.NewGuid(), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
