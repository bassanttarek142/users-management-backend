namespace UsersManagement.Api.Errors;

/// <summary>The requested item does not exist. The API answers with 404 Not Found.</summary>
public sealed class NotFoundException(string message) : Exception(message);
