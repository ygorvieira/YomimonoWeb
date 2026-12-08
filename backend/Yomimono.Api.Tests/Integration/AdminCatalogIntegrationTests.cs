using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Yomimono.Application.Auth.DTOs;
using Yomimono.Application.Authors.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Genres.DTOs;
using static Yomimono.Api.Tests.Integration.TestHelpers;

namespace Yomimono.Api.Tests.Integration;

[Collection("Integration")]
public class AdminCatalogIntegrationTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task Register_AdminEmail_ShouldReturnIsAdminTrue()
    {
        var auth = await RegisterAsync(factory.CreateClient(), CustomWebApplicationFactory.AdminEmail);
        auth.IsAdmin.ShouldBeTrue();
    }

    [Fact]
    public async Task Login_AdminEmail_ShouldReturnIsAdminTrue()
    {
        var client = factory.CreateClient();
        await RegisterAsync(client, CustomWebApplicationFactory.AdminEmail);

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginDto(CustomWebApplicationFactory.AdminEmail, Password));
        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponse>>();

        result!.Valid.ShouldBeTrue();
        result.Data!.IsAdmin.ShouldBeTrue();
    }

    [Fact]
    public async Task Register_RegularUser_ShouldReturnIsAdminFalse()
    {
        var auth = await RegisterAsync(factory.CreateClient());
        auth.IsAdmin.ShouldBeFalse();
    }

    [Fact]
    public async Task RegularUser_CanListAuthorsAndGenres()
    {
        var user = await NewUserClientAsync(factory);

        var authors = await user.GetFromJsonAsync<Result<IEnumerable<AuthorDto>>>("/api/authors");
        var genres = await user.GetFromJsonAsync<Result<IEnumerable<GenreDto>>>("/api/genres");

        authors!.Valid.ShouldBeTrue();
        authors.Data!.ShouldNotBeEmpty();
        genres!.Valid.ShouldBeTrue();
        genres.Data!.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task RegularUser_CannotCreateUpdateOrDeleteAuthors()
    {
        var user = await NewUserClientAsync(factory);
        var authors = await user.GetFromJsonAsync<Result<IEnumerable<AuthorDto>>>("/api/authors");
        var id = authors!.Data!.First().Id;

        (await user.PostAsJsonAsync("/api/authors", new CreateAuthorDto("Novo")))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await user.PutAsJsonAsync($"/api/authors/{id}", new UpdateAuthorDto("Outro")))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await user.DeleteAsync($"/api/authors/{id}"))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RegularUser_CannotCreateUpdateOrDeleteGenres()
    {
        var user = await NewUserClientAsync(factory);
        var genres = await user.GetFromJsonAsync<Result<IEnumerable<GenreDto>>>("/api/genres");
        var id = genres!.Data!.First().Id;

        (await user.PostAsJsonAsync("/api/genres", new CreateGenreDto("Novo")))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await user.PutAsJsonAsync($"/api/genres/{id}", new UpdateGenreDto("Outro")))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await user.DeleteAsync($"/api/genres/{id}"))
            .StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_CanCreateAuthorAndGenre_VisibleToOtherUsers()
    {
        var admin = await AdminClientAsync(factory);
        var user = await NewUserClientAsync(factory);
        var authorName = $"Autor {Guid.NewGuid():N}";
        var genreName = $"Gênero {Guid.NewGuid():N}";

        var authorResponse = await admin.PostAsJsonAsync("/api/authors", new CreateAuthorDto(authorName));
        authorResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var genreResponse = await admin.PostAsJsonAsync("/api/genres", new CreateGenreDto(genreName));
        genreResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var authors = await user.GetFromJsonAsync<Result<IEnumerable<AuthorDto>>>("/api/authors");
        var genres = await user.GetFromJsonAsync<Result<IEnumerable<GenreDto>>>("/api/genres");
        authors!.Data!.Select(a => a.Name).ShouldContain(authorName);
        genres!.Data!.Select(g => g.Name).ShouldContain(genreName);
    }
}
