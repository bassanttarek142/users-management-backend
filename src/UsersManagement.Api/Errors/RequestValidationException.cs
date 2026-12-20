namespace UsersManagement.Api.Errors;

/// <summary>
/// A field failed a rule that needs the database, such as an unknown role name.
/// The API answers with 400 Bad Request, in the same shape as attribute validation errors.
/// </summary>
public sealed class RequestValidationException(string field, string message) : Exception(message)
{
    public IDictionary<string, string[]> Errors { get; } = new Dictionary<string, string[]> { [field] = [message] };
}
