using Moq;
using Shouldly;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Handlers;
using Yomimono.Application.Comics.Queries;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class GetComicByIdQueryHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _repositoryMock = new();
    private readonly GetComicByIdQueryHandler _handler;

    public GetComicByIdQueryHandlerTests()
    {
        _handler = new GetComicByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingComic_ShouldReturnValidResult()
    {
        var comic = ComicTestData.Standalone(UserId, "Saga", 7);
        _repositoryMock.Setup(r => r.GetByIdAsync(comic.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(comic);

        var result = await _handler.Handle(new GetComicByIdQuery(comic.Id, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Name.ShouldBe("Saga");
        result.Data.Number.ShouldBe(7);
        result.Data.Source.ShouldBe(ComicSources.Standalone);
    }

    [Fact]
    public async Task Handle_NonExistingComic_ShouldReturnNotFound()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookEdition?)null);

        var result = await _handler.Handle(new GetComicByIdQuery(Guid.NewGuid(), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }
}
