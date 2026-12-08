using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Yomimono.Application.Books.DTOs;
using Yomimono.Application.Common;
using Yomimono.Application.Reports.DTOs;
using Yomimono.Infrastructure.Data;
using Yomimono.Infrastructure.Services;
using static Yomimono.Api.Tests.Integration.TestHelpers;

namespace Yomimono.Api.Tests.Integration;

[Collection("Integration")]
public class BooksOwnershipIntegrationTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task Books_WithoutToken_ShouldReturnUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/books");
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOnlyBooksOfAuthenticatedUser()
    {
        var alice = await NewUserClientAsync(factory);
        var bob = await NewUserClientAsync(factory);
        var aliceBook = await CreateBookAsync(alice, "Livro da Alice");
        var bobBook = await CreateBookAsync(bob, "Livro do Bob");

        var aliceList = await alice.GetFromJsonAsync<Result<PagedResult<BookDto>>>("/api/books");
        var bobList = await bob.GetFromJsonAsync<Result<PagedResult<BookDto>>>("/api/books");

        aliceList!.Valid.ShouldBeTrue();
        aliceList.Data!.Items.Select(b => b.Id).ShouldBe([aliceBook.Id]);
        bobList!.Valid.ShouldBeTrue();
        bobList.Data!.Items.Select(b => b.Id).ShouldBe([bobBook.Id]);
    }

    [Fact]
    public async Task BookOfAnotherUser_ShouldReturnNotFound_ForReadUpdateStatusAndDelete()
    {
        var alice = await NewUserClientAsync(factory);
        var bob = await NewUserClientAsync(factory);
        var aliceBook = await CreateBookAsync(alice, "Privado");
        var url = $"/api/books/{aliceBook.Id}";

        (await bob.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);

        var update = new UpdateBookDto("Hackeado", null, null, null, null, null, null, null, null, null, null);
        (await bob.PutAsJsonAsync(url, update)).StatusCode.ShouldBe(HttpStatusCode.NotFound);

        (await bob.PatchAsJsonAsync($"{url}/status", new UpdateBookStatusDto("Lido", true)))
            .StatusCode.ShouldBe(HttpStatusCode.NotFound);

        (await bob.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);

        var stillThere = await alice.GetFromJsonAsync<Result<BookDto>>(url);
        stillThere!.Valid.ShouldBeTrue();
        stillThere.Data!.Title.ShouldBe("Privado");
        stillThere.Data.ReadingStatus.ShouldBeNull();
    }

    [Fact]
    public async Task Owner_CanUpdateAndDeleteOwnBook()
    {
        var alice = await NewUserClientAsync(factory);
        var book = await CreateBookAsync(alice, "Original");
        var url = $"/api/books/{book.Id}";

        var update = new UpdateBookDto("Atualizado", null, null, null, null, null, null, null, null, null, null);
        var updateResponse = await alice.PutAsJsonAsync(url, update);
        updateResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<Result<BookDto>>();
        updated!.Valid.ShouldBeTrue();
        updated.Data!.Title.ShouldBe("Atualizado");

        (await alice.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await alice.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Reports_ShouldConsiderOnlyBooksOfAuthenticatedUser()
    {
        var alice = await NewUserClientAsync(factory);
        var bob = await NewUserClientAsync(factory);
        await CreateBookAsync(alice, "A1");
        await CreateBookAsync(alice, "A2");

        var aliceReport = await alice.GetFromJsonAsync<Result<ReportDto>>("/api/reports");
        var bobReport = await bob.GetFromJsonAsync<Result<ReportDto>>("/api/reports");

        aliceReport!.Valid.ShouldBeTrue();
        aliceReport.Data!.TotalBooks.ShouldBe(2);
        bobReport!.Valid.ShouldBeTrue();
        bobReport.Data!.TotalBooks.ShouldBe(0);
    }

    [Fact]
    public async Task AdminProvisioning_ShouldAssignOrphanBooksToAdmin()
    {
        var admin = await AdminClientAsync(factory);
        var other = await NewUserClientAsync(factory);
        var legacy = await CreateBookAsync(other, "Livro legado");

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE \"Books\" SET \"UserId\" = NULL WHERE \"Id\" = {legacy.Id}");

            var adminService = scope.ServiceProvider.GetRequiredService<AdminService>();
            await adminService.ProvisionAsync();
        }

        var adminView = await admin.GetFromJsonAsync<Result<BookDto>>($"/api/books/{legacy.Id}");
        adminView!.Valid.ShouldBeTrue();
        adminView.Data!.Title.ShouldBe("Livro legado");
        (await other.GetAsync($"/api/books/{legacy.Id}")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
