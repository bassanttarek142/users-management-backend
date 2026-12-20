using System.Net;
using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class GetUsersTests : ApiTestBase
{
    [Fact]
    public async Task Count_returns_the_number_of_users()
    {
        await CreateUserAsync(NewUser(email: "one@example.com"));
        await CreateUserAsync(NewUser(email: "two@example.com"));

        var count = await ReadAsync<int>(await Client.GetAsync($"{UsersUrl}/count"));

        Assert.Equal(2, count);
    }

    [Fact]
    public async Task Lists_every_user_with_their_roles()
    {
        await CreateUserAsync(NewUser("Mona", "Adel", "mona@example.com", "Examinee"));
        await CreateUserAsync(NewUser("Omar", "Hassan", "omar@example.com", "Admin", "Manager"));

        var users = await ListAsync("");

        Assert.Equal(2, users.Count);
        var omar = Assert.Single(users, u => u.FirstName == "Omar");
        Assert.Equal(new[] { "Admin", "Manager" }, omar.Roles.Order());
    }

    [Theory]
    [InlineData("mona", "mona@example.com")]
    [InlineData("HASSAN", "omar@example.com")]
    [InlineData("Omar Hass", "omar@example.com")]
    [InlineData("salma@", "salma@example.com")]
    public async Task Search_matches_names_and_email(string search, string expectedEmail)
    {
        await SeedThreeUsersAsync();

        var users = await ListAsync($"?search={Uri.EscapeDataString(search)}");

        Assert.Equal(expectedEmail, Assert.Single(users).Email);
    }

    [Fact]
    public async Task Filters_by_role()
    {
        await SeedThreeUsersAsync();

        var users = await ListAsync("?role=reviewer");

        Assert.Equal("salma@example.com", Assert.Single(users).Email);
    }

    [Fact]
    public async Task Filters_by_gender()
    {
        await SeedThreeUsersAsync();

        var users = await ListAsync("?gender=male");

        Assert.Equal("omar@example.com", Assert.Single(users).Email);
    }

    [Fact]
    public async Task Filters_by_active_and_verified_state()
    {
        await SeedThreeUsersAsync();

        var inactive = await ListAsync("?isActive=false");
        var verified = await ListAsync("?isVerified=true");

        Assert.Equal("salma@example.com", Assert.Single(inactive).Email);
        Assert.Equal("omar@example.com", Assert.Single(verified).Email);
    }

    [Fact]
    public async Task Returns_404_for_an_unknown_user()
    {
        var response = await Client.GetAsync($"{UsersUrl}/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    public async Task Search_treats_wildcard_characters_as_plain_text(string search)
    {
        await SeedThreeUsersAsync();

        var users = await ListAsync($"?search={Uri.EscapeDataString(search)}");

        Assert.Empty(users);
    }

    private async Task<List<UserResponse>> ListAsync(string query) =>
        await ReadAsync<List<UserResponse>>(await Client.GetAsync(UsersUrl + query));

    private async Task SeedThreeUsersAsync()
    {
        await CreateUserAsync(NewUser("Mona", "Adel", "mona@example.com", "Examinee"));

        var omar = NewUser("Omar", "Hassan", "omar@example.com", "Admin");
        omar["gender"] = "Male";
        omar["isVerified"] = true;
        await CreateUserAsync(omar);

        var salma = NewUser("Salma", "Fathy", "salma@example.com", "Reviewer");
        salma["isActive"] = false;
        await CreateUserAsync(salma);
    }
}
