using Moq;
using Shouldly;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Handlers;
using Yomimono.Application.Comics.Queries;
using Yomimono.Application.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class GetAllComicsQueryHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _repositoryMock = new();
    private readonly GetAllComicsQueryHandler _handler;

    public GetAllComicsQueryHandlerTests()
    {
        _handler = new GetAllComicsQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldMapStandaloneAndBookEditions()
    {
        var standalone = ComicTestData.Standalone(UserId);
        var fromBook = ComicTestData.FromBook(UserId);
        _repositoryMock.Setup(r => r.GetAllPagedAsync(UserId, null, null, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<BookEdition>([fromBook, standalone], 2, 1, 50, 1, false, false));

        var result = await _handler.Handle(new GetAllComicsQuery(UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.TotalCount.ShouldBe(2);
        var bookItem = result.Data.Items[0];
        bookItem.Source.ShouldBe(ComicSources.Book);
        bookItem.Name.ShouldBe("Batman");
        bookItem.Number.ShouldBe(404);
        bookItem.BookId.ShouldBe(fromBook.BookId);
        bookItem.BookTitle.ShouldBe("Batman: Ano Um");
        bookItem.Publisher.ShouldBe("DC Comics");
        bookItem.PublicationYear.ShouldBe(1987);
        bookItem.ReadingStatus.ShouldBe("Lido");
        bookItem.IsLiked.ShouldBeTrue();
        bookItem.AuthorIds.Length.ShouldBe(1);
        var standaloneItem = result.Data.Items[1];
        standaloneItem.Source.ShouldBe(ComicSources.Standalone);
        standaloneItem.BookId.ShouldBeNull();
        standaloneItem.BookTitle.ShouldBeNull();
        standaloneItem.Publisher.ShouldBe("DC Comics");
    }

    [Fact]
    public async Task Handle_BookEditionWithOwnData_ShouldOverrideOnlyFilledFields()
    {
        var edition = ComicTestData.FromBook(UserId);
        var ownGenre = Guid.NewGuid();
        edition.UpdateDetails(null, null, null, 2001, "Panini", [ownGenre], 24, "Própria", null, null, false).ShouldBeNull();
        _repositoryMock.Setup(r => r.GetAllPagedAsync(UserId, null, null, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<BookEdition>([edition], 1, 1, 50, 1, false, false));

        var item = (await _handler.Handle(new GetAllComicsQuery(UserId), CancellationToken.None)).Data!.Items.Single();

        item.PublicationYear.ShouldBe(2001);
        item.Publisher.ShouldBe("Panini");
        item.GenreIds.ShouldBe([ownGenre]);
        item.Description.ShouldBe("Própria");
        item.PageCount.ShouldBe(24);
        item.IsLiked.ShouldBeFalse();
        item.AuthorIds.ShouldBe(edition.Book!.BookAuthors.Select(a => a.AuthorId).ToArray());
        item.CoverUrl.ShouldBe("http://capa");
        item.ReadingStatus.ShouldBe("Lido");
    }

    [Fact]
    public async Task Handle_ShouldForwardFilters()
    {
        _repositoryMock.Setup(r => r.GetAllPagedAsync(UserId, "bat", ComicSources.Book, 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<BookEdition>([], 0, 2, 10, 0, false, true));

        var result = await _handler.Handle(
            new GetAllComicsQuery(UserId, "bat", ComicSources.Book, 2, 10), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Items.ShouldBeEmpty();
        result.Data.PageNumber.ShouldBe(2);
    }

    [Fact]
    public async Task Handle_InvalidSource_ShouldReturnInvalidResult()
    {
        var result = await _handler.Handle(new GetAllComicsQuery(UserId, null, "Outro"), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }
}
