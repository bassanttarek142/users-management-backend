using System.Net;
using System.Text.Json;
using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class SmokeTests : ApiTestBase
{
    [Fact]
    public async Task A_new_database_has_no_users()
    {
        var response = await Client.GetAsync($"{UsersUrl}/count");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, await ReadAsync<int>(response));
    }

    [Fact]
    public async Task Responses_are_plain_json_without_reference_metadata()
    {
        await CreateUserAsync(NewUser());

        var json = await Client.GetStringAsync(UsersUrl);
        using var document = JsonDocument.Parse(json);

        Assert.Equal(JsonValueKind.Array, document.RootElement.ValueKind);
        Assert.Equal(JsonValueKind.Array, document.RootElement[0].GetProperty("roles").ValueKind);
        Assert.DoesNotContain("$id", json);
    }
}
