using UsersManagement.Api.Dtos;

namespace UsersManagement.Api.Services;

/// <summary>
/// The rules for managing users. Methods throw <see cref="Errors.NotFoundException"/>,
/// <see cref="Errors.ConflictException"/> or <see cref="Errors.RequestValidationException"/>
/// when a request cannot be carried out.
/// </summary>
public interface IUserService
{
    Task<int> CountAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<UserSummaryDto>> ListAsync(UserQuery query, CancellationToken cancellationToken);

    Task<UserDetailsDto> GetAsync(int id, CancellationToken cancellationToken);

    Task<UserDetailsDto> CreateAsync(CreateUserDto request, CancellationToken cancellationToken);

    Task<UserDetailsDto> UpdateAsync(int id, UpdateUserDto request, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
