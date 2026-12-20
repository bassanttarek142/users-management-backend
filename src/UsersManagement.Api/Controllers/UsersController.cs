using Microsoft.AspNetCore.Mvc;
using UsersManagement.Api.Dtos;
using UsersManagement.Api.Services;

namespace UsersManagement.Api.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
public sealed class UsersController(IUserService users) : ControllerBase
{
    [HttpGet("count")]
    public Task<int> Count(CancellationToken cancellationToken) => users.CountAsync(cancellationToken);

    [HttpGet]
    public Task<IReadOnlyList<UserSummaryDto>> List([FromQuery] UserQuery query, CancellationToken cancellationToken) =>
        users.ListAsync(query, cancellationToken);

    [HttpGet("{id:int}")]
    public Task<UserDetailsDto> Get(int id, CancellationToken cancellationToken) =>
        users.GetAsync(id, cancellationToken);

    [HttpPost]
    public Task<UserDetailsDto> Create(CreateUserDto request, CancellationToken cancellationToken) =>
        users.CreateAsync(request, cancellationToken);

    [HttpPut("{id:int}")]
    public Task<UserDetailsDto> Update(int id, UpdateUserDto request, CancellationToken cancellationToken) =>
        users.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await users.DeleteAsync(id, cancellationToken);
        return Ok($"User with ID {id} has been deleted.");
    }
}
