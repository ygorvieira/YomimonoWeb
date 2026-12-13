using Moq;
using Shouldly;
using Yomimono.Application.Authors.Common;
using Yomimono.Application.Books.Commands;
using Yomimono.Application.Books.Common;
using Yomimono.Application.Books.DTOs;
using Yomimono.Application.Books.Handlers;
using Yomimono.Application.Genres.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Api.Tests.Handlers;

public class CreateBookCommandHandlerTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private readonly Mock<IBookRepository> _bookRepositoryMock;
    private readonly Mock<IAuthorRepository> _authorRepositoryMock;
    private readonly Mock<IGenreRepository> _genreRepositoryMock;
    private readonly CreateBookCommandHandler _handler;
    private readonly Guid _genreId = Guid.NewGuid();
    private readonly Guid _authorId = Guid.NewGuid();

    public CreateBookCommandHandlerTests()
    {
        _bookRepositoryMock = new Mock<IBookRepository>();
        _authorRepositoryMock = new Mock<IAuthorRepository>();
        _genreRepositoryMock = new Mock<IGenreRepository>();
        _handler = new CreateBookCommandHandler(
            _bookRepositoryMock.Object, _authorRepositoryMock.Object,
            _genreRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ValidBook_ShouldReturnValidResult()
    {
        var dto = new CreateBookDto(
            "Dom Casmurro", [_authorId],
            1899, "Editora Garnier", [_genreId], null, 256, null, null, false, null
        );

        var (author, _) = Author.Create("Machado de Assis");

        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Romance"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Title.ShouldBe("Dom Casmurro");
    }

    [Fact]
    public async Task Handle_InvalidGenre_ShouldReturnInvalidResult()
    {
        var dto = new CreateBookDto(
            "Dom Casmurro", [_authorId],
            1899, "Editora Garnier", [_genreId], null, 256, null, null, false, null
        );

        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Genre?)null);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_NullPageCount_ShouldReturnValidResult()
    {
        var dto = new CreateBookDto(
            "Sem páginas", [_authorId],
            2024, "Editora", [_genreId], null, null, null, null, false, null
        );

        var (author, _) = Author.Create("Autor");

        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Ficção"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.PageCount.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_DigitalBook_ShouldSetIsDigital()
    {
        var dto = new CreateBookDto(
            "Livro Digital", [_authorId],
            2024, "Editora", [_genreId], null, null, null, null, false, null,
            IsDigital: true
        );

        var (author, _) = Author.Create("Autor");

        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Tecnologia"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.IsDigital.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_TradePaperback_ShouldSetIsTradePaperback()
    {
        var dto = new CreateBookDto(
            "Edição Especial", [_authorId],
            2024, "Editora", [_genreId], null, 200, null, null, false, null,
            IsTradePaperback: true, Editions: [new("1ª Edição", 1)]
        );

        var (author, _) = Author.Create("Autor");

        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Ficção"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.IsTradePaperback.ShouldBeTrue();
        result.Data.Editions.Select(e => (e.Name, e.Number)).ShouldBe([("1ª Edição", 1)]);
    }

    [Fact]
    public async Task Handle_ShouldAssignBookToRequestingUser()
    {
        var dto = new CreateBookDto(
            "Dom Casmurro", [_authorId],
            1899, "Editora Garnier", [_genreId], null, 256, null, null, false, null
        );

        var (author, _) = Author.Create("Machado de Assis");
        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Romance"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        _bookRepositoryMock.Verify(r => r.AddAsync(
            It.Is<Book>(b => b.UserId == UserId), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyUserId_ShouldReturnInvalidResult()
    {
        var dto = new CreateBookDto(
            "Dom Casmurro", [_authorId],
            1899, "Editora Garnier", [_genreId], null, 256, null, null, false, null
        );

        var (author, _) = Author.Create("Machado de Assis");
        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Romance"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _handler.Handle(new CreateBookCommand(dto, Guid.Empty), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        _bookRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private void SetupValidAuthorAndGenre()
    {
        var (author, _) = Author.Create("Kentaro Miura");
        _genreRepositoryMock.Setup(r => r.GetByIdAsync(_genreId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Genre.Create("Mangá"));
        _authorRepositoryMock.Setup(r => r.GetByIdAsync(_authorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);
    }

    [Fact]
    public async Task Handle_WithSubtitleAndVolume_ShouldReturnThem()
    {
        SetupValidAuthorAndGenre();
        var dto = new CreateBookDto(
            "Berserk", [_authorId], 1990, "Panini", [_genreId], null, 220, null, null, false, null,
            Subtitle: "O Guerreiro Negro", Volume: 1);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Subtitle.ShouldBe("O Guerreiro Negro");
        result.Data.Volume.ShouldBe(1);
    }

    [Fact]
    public async Task Handle_WithoutSubtitleAndVolume_ShouldReturnNulls()
    {
        SetupValidAuthorAndGenre();
        var dto = new CreateBookDto(
            "Berserk", [_authorId], 1990, "Panini", [_genreId], null, 220, null, null, false, null,
            Subtitle: "   ");

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeTrue();
        result.Data.ShouldNotBeNull();
        result.Data.Subtitle.ShouldBeNull();
        result.Data.Volume.ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Handle_VolumeNotPositive_ShouldReturnInvalidResult(int volume)
    {
        SetupValidAuthorAndGenre();
        var dto = new CreateBookDto(
            "Berserk", [_authorId], 1990, "Panini", [_genreId], null, 220, null, null, false, null,
            Volume: volume);

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.Messages.ShouldContain("O volume deve ser maior que zero.");
        _bookRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_SubtitleTooLong_ShouldReturnInvalidResult()
    {
        SetupValidAuthorAndGenre();
        var dto = new CreateBookDto(
            "Berserk", [_authorId], 1990, "Panini", [_genreId], null, 220, null, null, false, null,
            Subtitle: new string('a', 201));

        var result = await _handler.Handle(new CreateBookCommand(dto, UserId), CancellationToken.None);

        result.Valid.ShouldBeFalse();
        result.Messages.ShouldContain("O subtítulo deve ter no máximo 200 caracteres.");
    }
}
