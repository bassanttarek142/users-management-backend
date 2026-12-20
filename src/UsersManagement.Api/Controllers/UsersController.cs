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
    public async Task<CreatedAtActionResult> Create(CreateUserDto request, CancellationToken cancellationToken)
    {
        var user = await users.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    [HttpPut("{id:int}")]
    public Task<UserDetailsDto> Update(int id, UpdateUserDto request, CancellationToken cancellationToken) =>
        users.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    public async Task<NoContentResult> Delete(int id, CancellationToken cancellationToken)
    {
        await users.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
