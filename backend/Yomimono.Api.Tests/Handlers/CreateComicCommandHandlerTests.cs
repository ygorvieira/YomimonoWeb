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

public class CreateComicCommandHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IComicRepository> _comicRepositoryMock = new();
    private readonly Mock<IBookRepository> _bookRepositoryMock = new();
    private readonly Mock<IAuthorRepository> _authorRepositoryMock = new();
    private readonly Mock<IGenreRepository> _genreRepositoryMock = new();
    private readonly CreateComicCommandHandler _handler;
    private readonly Guid _genreId = Guid.NewGuid();
    private readonly Guid _authorId = Guid.NewGuid();

    public CreateComicCommandHandlerTests()
    {
        _handler = new CreateComicCommandHandler(
            _comicRepositoryMock.Object, _bookRepositoryMock.Object,
            _authorRepositoryMock.Object, _genreRepositoryMock.Object);

        var (author, _) = Author.Create("Neil Gaiman");
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);
        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Fantasia"));
    }

    private CreateComicDto ValidDto(string name = "Sandman", int number = 1) =>
        new(name, number, [_authorId], 1989, "DC Comics", [_genreId], null, 32, null, "Lido", true, null, true);

    [Fact]
    public async Task Handle_ValidComic_ShouldCreateStandaloneComic()
    {
        BookEdition? saved = null;
        _comicRepositoryMock.Setup(r => r.AddAsync(It.IsAny<BookEdition>(), It.IsAny<CancellationToken>()))
            .Callback<BookEdition, CancellationToken>((e, _) => saved = e);

        var result = await _handler.Handle(new CreateComicCommand(ValidDto(), UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Name.ShouldBe("Sandman");
        result.Data.Number.ShouldBe(1);
        result.Data.Source.ShouldBe(ComicSources.Standalone);
        result.Data.BookId.ShouldBeNull();
        result.Data.GenreIds.ShouldBe([_genreId]);
        result.Data.IsDigital.ShouldBeTrue();
        saved.ShouldNotBeNull();
        saved.UserId.ShouldBe(UserId);
        saved.BookId.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_WithBook_ShouldRequireOnlyNameAndNumber_InheritRest_AndMarkBookAsTradePaperback()
    {
        var book = ComicTestData.Book(UserId, "Coletânea", isTradePaperback: false);
        _bookRepositoryMock.Setup(r => r.GetByIdAsync(book.Id, UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);
        var dto = new CreateComicDto("Batman", 1, [], null, null, [], null, null, null, null, false, null, BookId: book.Id);

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data!.Source.ShouldBe(ComicSources.Book);
        result.Data.BookId.ShouldBe(book.Id);
        result.Data.Publisher.ShouldBe("DC Comics");
        result.Data.PublicationYear.ShouldBe(1987);
        result.Data.AuthorIds.ShouldBe(book.BookAuthors.Select(a => a.AuthorId).ToArray());
        result.Data.ReadingStatus.ShouldBe("Lido");
        book.IsTradePaperback.ShouldBeTrue();
        _comicRepositoryMock.Verify(r => r.AddAsync(It.Is<BookEdition>(e => e.BookId == book.Id), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownBook_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { BookId = Guid.NewGuid() };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.Messages.ShouldContain("Livro não encontrado.");
        _comicRepositoryMock.Verify(r => r.AddAsync(It.IsAny<BookEdition>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnknownGenre_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { GenreIds = [Guid.NewGuid()] };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        _comicRepositoryMock.Verify(r => r.AddAsync(It.IsAny<BookEdition>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnknownAuthor_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { AuthorIds = [Guid.NewGuid()] };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_StandaloneWithoutAuthorsOrOrganizers_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { AuthorIds = [], OrganizerIds = null };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("Sandman", 0)]
    public async Task Handle_InvalidNameOrNumber_ShouldReturnInvalidResult(string name, int number)
    {
        var result = await _handler.Handle(new CreateComicCommand(ValidDto(name, number), UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_StandaloneMissingPublisher_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { Publisher = "" };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_StandaloneMissingYear_ShouldReturnInvalidResult()
    {
        var dto = ValidDto() with { PublicationYear = null };

        var result = await _handler.Handle(new CreateComicCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }
}
