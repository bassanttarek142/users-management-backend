using System.Net;
using System.Net.Http.Json;
using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class UpdateAndDeleteUserTests : ApiTestBase
{
    [Fact]
    public async Task Update_changes_the_fields_and_replaces_the_roles()
    {
        var created = await CreateUserAsync(NewUser(roles: ["Examinee"]));
        var changes = NewUser("Mona", "Kamal", "mona.kamal@example.com", "Reviewer", "Writer");
        changes["isActive"] = false;

        var response = await Client.PutAsJsonAsync($"{UsersUrl}/{created.Id}", changes);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await ReadAsync<UserResponse>(await Client.GetAsync($"{UsersUrl}/{created.Id}"));
        Assert.Equal("Kamal", user.LastName);
        Assert.Equal("mona.kamal@example.com", user.Email);
        Assert.False(user.IsActive);
        Assert.Equal(new[] { "Reviewer", "Writer" }, user.Roles.Order());
    }

    [Fact]
    public async Task Update_rejects_a_role_that_does_not_exist()
    {
        var created = await CreateUserAsync(NewUser());

        var response = await Client.PutAsJsonAsync($"{UsersUrl}/{created.Id}", NewUser(roles: ["Wizard"]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_returns_404_for_an_unknown_user()
    {
        var response = await Client.PutAsJsonAsync($"{UsersUrl}/999", NewUser());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_user()
    {
        var created = await CreateUserAsync(NewUser());

        var response = await Client.DeleteAsync($"{UsersUrl}/{created.Id}");

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"{UsersUrl}/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_returns_404_for_an_unknown_user()
    {
        var response = await Client.DeleteAsync($"{UsersUrl}/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_rejects_an_email_that_another_user_has()
    {
        await CreateUserAsync(NewUser(email: "omar@example.com"));
        var mona = await CreateUserAsync(NewUser(email: "mona@example.com"));

        var response = await Client.PutAsJsonAsync($"{UsersUrl}/{mona.Id}", NewUser(email: "OMAR@example.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_accepts_the_users_own_email()
    {
        var mona = await CreateUserAsync(NewUser(email: "mona@example.com"));

        var response = await Client.PutAsJsonAsync($"{UsersUrl}/{mona.Id}", NewUser(lastName: "Kamal", email: "mona@example.com"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_rejects_an_empty_role_list()
    {
        var created = await CreateUserAsync(NewUser());
        var changes = NewUser();
        changes["roles"] = Array.Empty<string>();

        var response = await Client.PutAsJsonAsync($"{UsersUrl}/{created.Id}", changes);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
