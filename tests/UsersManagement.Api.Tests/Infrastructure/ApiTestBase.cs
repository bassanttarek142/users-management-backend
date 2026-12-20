using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UsersManagement.Api.Tests.Infrastructure;

/// <summary>
/// xUnit creates a new instance of the test class for every test,
/// so every test gets its own API host and its own empty database.
/// </summary>
public abstract class ApiTestBase : IDisposable
{
    protected const string UsersUrl = "/api/users";

    // The API writes JSON with reference metadata ($id / $values), so responses are read the same way.
    protected static readonly JsonSerializerOptions ResponseJson = new(JsonSerializerDefaults.Web)
    {
        ReferenceHandler = ReferenceHandler.Preserve,
    };

    protected ApiTestBase()
    {
        Factory = new UsersApiFactory();
        Client = Factory.CreateClient();
    }

    protected UsersApiFactory Factory { get; }

    protected HttpClient Client { get; }

    /// <summary>A request body that passes validation. Tests change or remove fields to build other cases.</summary>
    protected static Dictionary<string, object?> NewUser(
        string firstName = "Mona",
        string lastName = "Adel",
        string email = "mona.adel@example.com",
        params string[] roles) =>
        new()
        {
            ["firstName"] = firstName,
            ["lastName"] = lastName,
            ["email"] = email,
            ["mobileNumber"] = "01000000001",
            ["gender"] = "Female",
            ["roles"] = roles.Length > 0 ? roles : ["Examinee"],
        };

    protected Task<HttpResponseMessage> PostUserAsync(object body) => Client.PostAsJsonAsync(UsersUrl, body);

    protected async Task<UserResponse> CreateUserAsync(object body)
    {
        var response = await PostUserAsync(body);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return await ReadAsync<UserResponse>(response);
    }

    protected static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        var value = await response.Content.ReadFromJsonAsync<T>(ResponseJson);
        Assert.NotNull(value);
        return value;
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
        GC.SuppressFinalize(this);
    }
}
