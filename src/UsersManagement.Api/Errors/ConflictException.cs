namespace UsersManagement.Api.Errors;

/// <summary>The request clashes with data that already exists, such as a used email. The API answers with 409 Conflict.</summary>
public sealed class ConflictException(string message) : Exception(message);
