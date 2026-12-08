using System.Net.Http.Headers;
using System.Net.Http.Json;
using Yomimono.Application.Auth.DTOs;
using Yomimono.Application.Authors.DTOs;
using Yomimono.Application.Books.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Genres.DTOs;

namespace Yomimono.Api.Tests.Integration;

internal static class TestHelpers
{
    public const string Password = "Abcd1234";

    public static string UniqueEmail() => $"test-{Guid.NewGuid():N}@test.com";

    public static async Task<AuthResponse> RegisterAsync(HttpClient client, string? email = null)
    {
        email ??= UniqueEmail();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterDto(email, Password, email[..email.IndexOf('@')]));
        if (!response.IsSuccessStatusCode)
        {
            response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto(email, Password));
            response.EnsureSuccessStatusCode();
        }
        var result = await response.Content.ReadFromJsonAsync<Result<AuthResponse>>();
        return result!.Data!;
    }

    public static HttpClient Authenticated(CustomWebApplicationFactory factory, AuthResponse auth)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return client;
    }

    public static async Task<HttpClient> NewUserClientAsync(CustomWebApplicationFactory factory)
    {
        var auth = await RegisterAsync(factory.CreateClient());
        return Authenticated(factory, auth);
    }

    public static async Task<HttpClient> AdminClientAsync(CustomWebApplicationFactory factory)
    {
        var auth = await RegisterAsync(factory.CreateClient(), CustomWebApplicationFactory.AdminEmail);
        return Authenticated(factory, auth);
    }

    public static async Task<CreateBookDto> NewBookDtoAsync(HttpClient client, string title)
    {
        var genres = await client.GetFromJsonAsync<Result<IEnumerable<GenreDto>>>("/api/genres");
        var authors = await client.GetFromJsonAsync<Result<IEnumerable<AuthorDto>>>("/api/authors");
        return new CreateBookDto(
            title, [authors!.Data!.First().Id], 2000, "Editora",
            [genres!.Data!.First().Id], null, 120, null, null, false, null);
    }

    public static async Task<BookDto> CreateBookAsync(HttpClient client, string title)
    {
        var response = await client.PostAsJsonAsync("/api/books", await NewBookDtoAsync(client, title));
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<BookDto>>();
        return result!.Data!;
    }
}
