using UsersManagement.Api.Tests.Infrastructure;

namespace UsersManagement.Api.Tests;

public sealed class CorsTests : ApiTestBase
{
    [Fact]
    public async Task Allows_the_configured_front_end()
    {
        var response = await SendPreflightAsync("http://localhost:4200");

        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins));
        Assert.Equal("http://localhost:4200", Assert.Single(origins));
    }

    [Fact]
    public async Task Does_not_allow_other_websites()
    {
        var response = await SendPreflightAsync("https://unknown.example.com");

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private Task<HttpResponseMessage> SendPreflightAsync(string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, UsersUrl);
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        return Client.SendAsync(request);
    }
}
