using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Yomimono.Application.Books.DTOs;
using Yomimono.Application.Common;
using static Yomimono.Api.Tests.Integration.TestHelpers;

namespace Yomimono.Api.Tests.Integration;

[Collection("Integration")]
public class BookSubtitleVolumeIntegrationTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private static async Task<BookDto> CreateAsync(HttpClient client, string title, string? subtitle, int? volume)
    {
        var dto = await NewBookDtoAsync(client, title) with { Subtitle = subtitle, Volume = volume };
        var response = await client.PostAsJsonAsync("/api/books", dto);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<Result<BookDto>>();
        result!.Valid.ShouldBeTrue();
        return result.Data!;
    }

    [Fact]
    public async Task Create_WithSubtitleAndVolume_ShouldPersistAndReturnThem()
    {
        var client = await NewUserClientAsync(factory);

        var created = await CreateAsync(client, "Berserk", "O Guerreiro Negro", 1);
        created.Subtitle.ShouldBe("O Guerreiro Negro");
        created.Volume.ShouldBe(1);

        var fetched = await client.GetFromJsonAsync<Result<BookDto>>($"/api/books/{created.Id}");
        fetched!.Valid.ShouldBeTrue();
        fetched.Data!.Subtitle.ShouldBe("O Guerreiro Negro");
        fetched.Data.Volume.ShouldBe(1);
    }

    [Fact]
    public async Task Create_WithInvalidVolume_ShouldReturnBadRequest()
    {
        var client = await NewUserClientAsync(factory);
        var dto = await NewBookDtoAsync(client, "Berserk") with { Volume = 0 };

        var response = await client.PostAsJsonAsync("/api/books", dto);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<Result<BookDto>>();
        result!.Valid.ShouldBeFalse();
        result.Messages.ShouldContain("O volume deve ser maior que zero.");
    }

    [Fact]
    public async Task Update_ShouldChangeKeepAndClearSubtitleAndVolume()
    {
        var client = await NewUserClientAsync(factory);
        var book = await CreateAsync(client, "Berserk", null, null);
        var url = $"/api/books/{book.Id}";
        var empty = new UpdateBookDto(null, null, null, null, null, null, null, null, null, null, null);

        var set = await client.PutAsJsonAsync(url, empty with { Subtitle = "O Guerreiro Negro", Volume = 2 });
        set.StatusCode.ShouldBe(HttpStatusCode.OK);

        await client.PutAsJsonAsync(url, empty with { Title = "Berserk Deluxe" });
        var kept = await client.GetFromJsonAsync<Result<BookDto>>(url);
        kept!.Valid.ShouldBeTrue();
        kept.Data!.Subtitle.ShouldBe("O Guerreiro Negro");
        kept.Data.Volume.ShouldBe(2);

        await client.PutAsJsonAsync(url, empty with { Subtitle = "", Volume = 0 });
        var cleared = await client.GetFromJsonAsync<Result<BookDto>>(url);
        cleared!.Valid.ShouldBeTrue();
        cleared.Data!.Subtitle.ShouldBeNull();
        cleared.Data.Volume.ShouldBeNull();
    }

    [Fact]
    public async Task GetAll_ShouldOrderSameTitleByVolume()
    {
        var client = await NewUserClientAsync(factory);
        var vol2 = await CreateAsync(client, "Berserk", null, 2);
        var vol10 = await CreateAsync(client, "Berserk", null, 10);
        var noVolume = await CreateAsync(client, "Berserk", null, null);
        var vol1 = await CreateAsync(client, "Berserk", null, 1);

        var list = await client.GetFromJsonAsync<Result<PagedResult<BookDto>>>("/api/books");

        list!.Valid.ShouldBeTrue();
        list.Data!.Items.Select(b => b.Id).ShouldBe([noVolume.Id, vol1.Id, vol2.Id, vol10.Id]);
    }

    [Fact]
    public async Task GetAll_SearchTerm_ShouldMatchSubtitle()
    {
        var client = await NewUserClientAsync(factory);
        var lotr = await CreateAsync(client, "O Senhor dos Anéis", "A Sociedade do Anel", 1);
        await CreateAsync(client, "O Senhor dos Anéis", "As Duas Torres", 2);

        var list = await client.GetFromJsonAsync<Result<PagedResult<BookDto>>>("/api/books?searchTerm=Sociedade");

        list!.Valid.ShouldBeTrue();
        list.Data!.Items.Select(b => b.Id).ShouldBe([lotr.Id]);
    }
}
