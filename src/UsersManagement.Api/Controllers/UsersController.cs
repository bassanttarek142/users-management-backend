using Microsoft.AspNetCore.Mvc;
using UsersManagement.Api.Dtos;
using UsersManagement.Api.Services;

namespace UsersManagement.Api.Controllers;

/// <summary>Create, read, update and delete users.</summary>
[ApiController]
[Route("api/users")]
[Produces("application/json")]
public sealed class UsersController(IUserService users) : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    /// <summary>Counts all users.</summary>
    [HttpGet("count")]
    [ProducesResponseType<int>(StatusCodes.Status200OK)]
    public Task<int> Count(CancellationToken cancellationToken) => users.CountAsync(cancellationToken);

    /// <summary>Lists users one page at a time, in the order they were created.</summary>
    /// <response code="200">One page of users that match the filters.</response>
    /// <response code="400">The page or page size is out of range.</response>
    [HttpGet]
    [ProducesResponseType<PagedResult<UserSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    public Task<PagedResult<UserSummaryDto>> List([FromQuery] UserQuery query, CancellationToken cancellationToken) =>
        users.ListAsync(query, cancellationToken);

    /// <summary>Gets one user with all their details.</summary>
    /// <response code="200">The user.</response>
    /// <response code="404">No user has this id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<UserDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public Task<UserDetailsDto> Get(int id, CancellationToken cancellationToken) =>
        users.GetAsync(id, cancellationToken);

    /// <summary>Creates a user.</summary>
    /// <remarks>The email is stored trimmed and in lower case, and must not belong to another user.</remarks>
    /// <response code="201">The new user. The Location header points to it.</response>
    /// <response code="400">A field is missing or invalid, or a role does not exist.</response>
    /// <response code="409">Another user already has this email.</response>
    [HttpPost]
    [ProducesResponseType<UserDetailsDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<CreatedAtActionResult> Create(CreateUserDto request, CancellationToken cancellationToken)
    {
        var user = await users.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    /// <summary>Changes a user.</summary>
    /// <remarks>Only the fields that are sent change. Sending roles replaces all of the user's roles.</remarks>
    /// <response code="200">The user after the change.</response>
    /// <response code="400">A field is invalid, or a role does not exist.</response>
    /// <response code="404">No user has this id.</response>
    /// <response code="409">Another user already has this email.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<UserDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public Task<UserDetailsDto> Update(int id, UpdateUserDto request, CancellationToken cancellationToken) =>
        users.UpdateAsync(id, request, cancellationToken);

    /// <summary>Deletes a user.</summary>
    /// <response code="204">The user was deleted.</response>
    /// <response code="404">No user has this id.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<NoContentResult> Delete(int id, CancellationToken cancellationToken)
    {
        await users.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
