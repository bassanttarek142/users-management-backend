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

        var items = document.RootElement.GetProperty("items");
        Assert.Equal(JsonValueKind.Array, items.ValueKind);
        Assert.Equal(JsonValueKind.Array, items[0].GetProperty("roles").ValueKind);
        Assert.DoesNotContain("$id", json);
    }

    [Fact]
    public async Task Errors_are_problem_details()
    {
        var response = await Client.GetAsync($"{UsersUrl}/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(404, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("User with ID 999 was not found.", problem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Unknown_roles_are_reported_as_a_validation_error_on_roles()
    {
        var response = await PostUserAsync(NewUser(roles: ["Wizard"]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var errors = problem.RootElement.GetProperty("errors").GetProperty("Roles");
        Assert.Equal("Unknown roles: Wizard.", errors[0].GetString());
    }

    [Fact]
    public async Task The_health_endpoint_reports_a_working_database()
    {
        var response = await Client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
