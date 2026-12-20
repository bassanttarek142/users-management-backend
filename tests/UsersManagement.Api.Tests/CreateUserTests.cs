using System.Net;
using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class CreateUserTests : ApiTestBase
{
    [Fact]
    public async Task Creates_a_user_with_its_roles()
    {
        var created = await CreateUserAsync(NewUser(roles: ["Reviewer", "Writer"]));

        Assert.True(created.Id > 0);
        Assert.Equal("Mona", created.FirstName);
        Assert.Equal("Adel", created.LastName);
        Assert.Equal("mona.adel@example.com", created.Email);
        Assert.Equal(new[] { "Reviewer", "Writer" }, created.Roles.Order());
    }

    [Fact]
    public async Task A_created_user_can_be_read_back()
    {
        var body = NewUser();
        body["category1"] = "Grade 10";
        body["registrationCode"] = "REG-1";
        var created = await CreateUserAsync(body);

        var user = await ReadAsync<UserResponse>(await Client.GetAsync($"{UsersUrl}/{created.Id}"));

        Assert.Equal("01000000001", user.MobileNumber);
        Assert.Equal("Female", user.Gender);
        Assert.Equal("Grade 10", user.Category1);
        Assert.Equal("REG-1", user.RegistrationCode);
        Assert.Equal(new[] { "Examinee" }, user.Roles);
    }

    [Fact]
    public async Task New_users_are_active_and_not_verified_by_default()
    {
        var created = await CreateUserAsync(NewUser());

        Assert.True(created.IsActive);
        Assert.False(created.IsVerified);
    }

    [Fact]
    public async Task Rejects_a_role_that_does_not_exist()
    {
        var response = await PostUserAsync(NewUser(roles: ["Examinee", "Wizard"]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Wizard", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("email")]
    [InlineData("roles")]
    public async Task Rejects_a_user_without_a_required_field(string field)
    {
        var body = NewUser();
        body.Remove(field);

        var response = await PostUserAsync(body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Rejects_an_invalid_email()
    {
        var response = await PostUserAsync(NewUser(email: "not-an-email"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Rejects_a_registration_code_longer_than_10_characters()
    {
        var body = NewUser();
        body["registrationCode"] = "12345678901";

        var response = await PostUserAsync(body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task The_mobile_number_is_optional()
    {
        var body = NewUser();
        body.Remove("mobileNumber");

        var created = await CreateUserAsync(body);

        var user = await ReadAsync<UserResponse>(await Client.GetAsync($"{UsersUrl}/{created.Id}"));
        Assert.Null(user.MobileNumber);
    }

    [Fact]
    public async Task Rejects_an_email_that_is_already_used()
    {
        await CreateUserAsync(NewUser(email: "mona@example.com"));

        var response = await PostUserAsync(NewUser(firstName: "Copy", email: " Mona@Example.com "));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(1, await ReadAsync<int>(await Client.GetAsync($"{UsersUrl}/count")));
    }

    [Fact]
    public async Task Stores_the_email_trimmed_and_in_lower_case()
    {
        var created = await CreateUserAsync(NewUser(email: " Mona.Adel@Example.com"));

        Assert.Equal("mona.adel@example.com", created.Email);
    }

    [Fact]
    public async Task Rejects_a_user_without_any_role()
    {
        var body = NewUser();
        body["roles"] = Array.Empty<string>();

        var response = await PostUserAsync(body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Ignores_case_and_repeated_role_names()
    {
        var created = await CreateUserAsync(NewUser(roles: ["Admin", "admin", "ADMIN", "reviewer"]));

        Assert.Equal(new[] { "Admin", "Reviewer" }, created.Roles.Order());
    }

    [Fact]
    public async Task Records_the_creation_time_in_utc()
    {
        var created = await CreateUserAsync(NewUser());

        var json = await Client.GetStringAsync($"{UsersUrl}/{created.Id}");

        Assert.Contains("\"createdAt\":\"2026-01-15T09:30:00Z\"", json);
    }

    [Fact]
    public async Task Answers_201_with_the_location_of_the_new_user()
    {
        var response = await PostUserAsync(NewUser());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadAsync<UserResponse>(response);
        Assert.Equal($"/api/users/{created.Id}", response.Headers.Location?.AbsolutePath);
    }
}
