using System.Net;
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
}
