using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Yomimono.Application.Authors.DTOs;
using Yomimono.Application.Books.DTOs;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Genres.DTOs;
using static Yomimono.Api.Tests.Integration.TestHelpers;

namespace Yomimono.Api.Tests.Integration;

[Collection("Integration")]
public class ComicsIntegrationTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private const string BookEditionMessage = "Edições de encadernados devem ser alteradas pelo livro.";

    private static async Task<CreateComicDto> NewComicDtoAsync(HttpClient client, string name, int number)
    {
        var genres = await client.GetFromJsonAsync<Result<IEnumerable<GenreDto>>>("/api/genres");
        var authors = await client.GetFromJsonAsync<Result<IEnumerable<AuthorDto>>>("/api/authors");
        return new CreateComicDto(
            name, number, [authors!.Data!.First().Id], 1989, "DC Comics",
            [genres!.Data!.First().Id], null, 32, null, null, false, null);
    }

    private static async Task<ComicDto> CreateComicAsync(HttpClient client, string name, int number)
    {
        var response = await client.PostAsJsonAsync("/api/comics", await NewComicDtoAsync(client, name, number));
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<Result<ComicDto>>();
        result!.Valid.ShouldBeTrue();
        return result.Data!;
    }

    private static async Task<BookDto> CreateTradePaperbackAsync(HttpClient client, string title, params BookEditionDto[] editions)
    {
        var dto = await NewBookDtoAsync(client, title) with { IsTradePaperback = true, Editions = editions };
        var response = await client.PostAsJsonAsync("/api/books", dto);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Result<BookDto>>())!.Data!;
    }

    private static async Task<PagedResult<ComicDto>> ListAsync(HttpClient client, string query = "")
    {
        var result = await client.GetFromJsonAsync<Result<PagedResult<ComicDto>>>($"/api/comics{query}");
        result!.Valid.ShouldBeTrue();
        return result.Data!;
    }

    [Fact]
    public async Task Comics_WithoutToken_ShouldReturnUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/comics");
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_ShouldCombineBookEditionsAndStandaloneComics_OnlyOfCurrentUser()
    {
        var alice = await NewUserClientAsync(factory);
        var bob = await NewUserClientAsync(factory);
        var book = await CreateTradePaperbackAsync(alice, "Batman: Ano Um",
            new BookEditionDto("Batman", 404), new BookEditionDto("Batman", 405));
        await CreateComicAsync(alice, "Sandman", 1);
        await CreateComicAsync(bob, "Saga", 1);

        var list = await ListAsync(alice);

        list.TotalCount.ShouldBe(3);
        list.Items.Select(c => (c.Name, c.Number, c.Source)).ShouldBe([
            ("Batman", 404, ComicSources.Book),
            ("Batman", 405, ComicSources.Book),
            ("Sandman", 1, ComicSources.Standalone)
        ]);
        var edition = list.Items[0];
        edition.BookId.ShouldBe(book.Id);
        edition.BookTitle.ShouldBe("Batman: Ano Um");
        edition.Publisher.ShouldBe(book.Publisher);
        edition.GenreIds.ShouldBe(book.GenreIds);
    }

    [Fact]
    public async Task GetAll_ShouldFilterBySourceAndSearchTerm_AndPaginate()
    {
        var alice = await NewUserClientAsync(factory);
        await CreateTradePaperbackAsync(alice, "Encadernado", new BookEditionDto("Batman", 1));
        await CreateComicAsync(alice, "Sandman", 1);
        await CreateComicAsync(alice, "Sandman", 2);

        (await ListAsync(alice, "?source=Book")).Items.Select(c => c.Name).ShouldBe(["Batman"]);
        (await ListAsync(alice, "?source=Standalone")).TotalCount.ShouldBe(2);
        (await ListAsync(alice, "?searchTerm=Sand")).TotalCount.ShouldBe(2);

        var page2 = await ListAsync(alice, "?page=2&pageSize=2");
        page2.TotalCount.ShouldBe(3);
        page2.TotalPages.ShouldBe(2);
        page2.Items.Single().Number.ShouldBe(2);

        (await alice.GetAsync("/api/comics?pageSize=101")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await alice.GetAsync("/api/comics?source=Outro")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeletedBook_ShouldRemoveItsEditionsFromCatalog()
    {
        var alice = await NewUserClientAsync(factory);
        var book = await CreateTradePaperbackAsync(alice, "Vai sumir", new BookEditionDto("X-Men", 1));

        (await alice.DeleteAsync($"/api/books/{book.Id}")).EnsureSuccessStatusCode();

        (await ListAsync(alice)).TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task UpdatingBookEditions_ShouldBeReflectedInCatalog()
    {
        var alice = await NewUserClientAsync(factory);
        var book = await CreateTradePaperbackAsync(alice, "Encadernado", new BookEditionDto("Batman", 1));

        var update = new UpdateBookDto(null, null, null, null, null, null, null, null, "Lido", null, null,
            Editions: [new BookEditionDto("Batman", 2), new BookEditionDto("Detective Comics", 27)]);
        (await alice.PutAsJsonAsync($"/api/books/{book.Id}", update)).StatusCode.ShouldBe(HttpStatusCode.OK);

        var list = await ListAsync(alice);
        list.Items.Select(c => (c.Name, c.Number)).ShouldBe([("Batman", 2), ("Detective Comics", 27)]);
        list.Items.ShouldAllBe(c => c.ReadingStatus == "Lido" && c.BookId == book.Id);
    }

    [Fact]
    public async Task Owner_CanCrudStandaloneComic()
    {
        var alice = await NewUserClientAsync(factory);
        var comic = await CreateComicAsync(alice, "Sandman", 1);
        var url = $"/api/comics/{comic.Id}";

        var get = await alice.GetFromJsonAsync<Result<ComicDto>>(url);
        get!.Valid.ShouldBeTrue();
        get.Data!.Source.ShouldBe(ComicSources.Standalone);

        var update = new UpdateComicDto("Sandman: Prelúdios", 2, null, null, null, null, null, null, null, null, null, null);
        var updateResponse = await alice.PutAsJsonAsync(url, update);
        updateResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<Result<ComicDto>>();
        updated!.Valid.ShouldBeTrue();
        updated.Data!.Name.ShouldBe("Sandman: Prelúdios");
        updated.Data.Number.ShouldBe(2);
        updated.Data.AuthorIds.ShouldBe(comic.AuthorIds);

        var statusResponse = await alice.PatchAsJsonAsync($"{url}/status", new UpdateComicStatusDto("Lido", true));
        statusResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var status = await statusResponse.Content.ReadFromJsonAsync<Result<ComicDto>>();
        status!.Data!.ReadingStatus.ShouldBe("Lido");
        status.Data.IsLiked.ShouldBeTrue();

        (await alice.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await alice.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ListAsync(alice)).TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Create_InvalidComic_ShouldReturnBadRequest()
    {
        var alice = await NewUserClientAsync(factory);
        var dto = await NewComicDtoAsync(alice, "Sem número", 0);

        var response = await alice.PostAsJsonAsync("/api/comics", dto);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<Result<ComicDto>>();
        result!.Valid.ShouldBeFalse();
    }

    [Fact]
    public async Task BookEdition_IsReadOnlyInCatalog()
    {
        var alice = await NewUserClientAsync(factory);
        await CreateTradePaperbackAsync(alice, "Encadernado", new BookEditionDto("Batman", 1));
        var edition = (await ListAsync(alice)).Items.Single();
        var url = $"/api/comics/{edition.Id}";

        (await alice.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.OK);

        var update = new UpdateComicDto("Outro", null, null, null, null, null, null, null, null, null, null, null);
        var put = await alice.PutAsJsonAsync(url, update);
        put.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await put.Content.ReadFromJsonAsync<Result<ComicDto>>())!.Messages.ShouldContain(BookEditionMessage);

        (await alice.PatchAsJsonAsync($"{url}/status", new UpdateComicStatusDto("Lido", null)))
            .StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await alice.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        (await ListAsync(alice)).Items.Single().Name.ShouldBe("Batman");
    }

    [Fact]
    public async Task ComicOfAnotherUser_ShouldReturnNotFound()
    {
        var alice = await NewUserClientAsync(factory);
        var bob = await NewUserClientAsync(factory);
        var comic = await CreateComicAsync(alice, "Privada", 1);
        await CreateTradePaperbackAsync(alice, "Encadernado", new BookEditionDto("Batman", 1));
        var edition = (await ListAsync(alice, "?source=Book")).Items.Single();

        foreach (var id in new[] { comic.Id, edition.Id })
        {
            var url = $"/api/comics/{id}";
            (await bob.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            var update = new UpdateComicDto("Hackeada", null, null, null, null, null, null, null, null, null, null, null);
            (await bob.PutAsJsonAsync(url, update)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await bob.PatchAsJsonAsync($"{url}/status", new UpdateComicStatusDto("Lido", true)))
                .StatusCode.ShouldBe(HttpStatusCode.NotFound);
            (await bob.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        var stillThere = await alice.GetFromJsonAsync<Result<ComicDto>>($"/api/comics/{comic.Id}");
        stillThere!.Data!.Name.ShouldBe("Privada");
    }
}
