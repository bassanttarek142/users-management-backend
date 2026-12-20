using Microsoft.EntityFrameworkCore;
using UsersManagement.Api.Data;
using UsersManagement.Api.Dtos;
using UsersManagement.Api.Errors;
using UsersManagement.Api.Models;

namespace UsersManagement.Api.Services;

public sealed class UserService(ApplicationDbContext db, TimeProvider timeProvider) : IUserService
{
    public Task<int> CountAsync(CancellationToken cancellationToken) => db.Users.CountAsync(cancellationToken);

    public async Task<PagedResult<UserSummaryDto>> ListAsync(UserQuery query, CancellationToken cancellationToken)
    {
        var users = Filter(db.Users.AsNoTracking(), query);

        var totalCount = await users.CountAsync(cancellationToken);
        var items = await users
            .OrderBy(user => user.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(UserMappings.ToSummary)
            .ToListAsync(cancellationToken);

        return new PagedResult<UserSummaryDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<UserDetailsDto> GetAsync(int id, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .AsNoTracking()
            .Include(user => user.Roles)
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken)
            ?? throw UserNotFound(id);

        return user.ToDetails();
    }

    public async Task<UserDetailsDto> CreateAsync(CreateUserDto request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        await EnsureEmailIsFreeAsync(email, exceptUserId: null, cancellationToken);

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            MobileNumber = request.MobileNumber,
            BirthDate = request.BirthDate,
            Gender = request.Gender,
            Category1 = request.Category1,
            Category2 = request.Category2,
            Category3 = request.Category3,
            Category4 = request.Category4,
            RegistrationDate = request.RegistrationDate,
            SubscriptionExpirationDate = request.SubscriptionExpirationDate,
            RegistrationCode = request.RegistrationCode,
            Identifier = request.Identifier,
            IsVerified = request.IsVerified,
            IsActive = request.IsActive,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
            Roles = await FindRolesAsync(request.Roles, cancellationToken),
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user.ToDetails();
    }

    public async Task<UserDetailsDto> UpdateAsync(int id, UpdateUserDto request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(user => user.Roles)
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken)
            ?? throw UserNotFound(id);

        if (request.Email is not null)
        {
            var email = NormalizeEmail(request.Email);
            await EnsureEmailIsFreeAsync(email, exceptUserId: id, cancellationToken);
            user.Email = email;
        }

        // A field that is not sent (null) keeps its current value.
        user.FirstName = request.FirstName?.Trim() ?? user.FirstName;
        user.LastName = request.LastName?.Trim() ?? user.LastName;
        user.MobileNumber = request.MobileNumber ?? user.MobileNumber;
        user.BirthDate = request.BirthDate ?? user.BirthDate;
        user.Gender = request.Gender ?? user.Gender;
        user.Category1 = request.Category1 ?? user.Category1;
        user.Category2 = request.Category2 ?? user.Category2;
        user.Category3 = request.Category3 ?? user.Category3;
        user.Category4 = request.Category4 ?? user.Category4;
        user.RegistrationDate = request.RegistrationDate ?? user.RegistrationDate;
        user.SubscriptionExpirationDate = request.SubscriptionExpirationDate ?? user.SubscriptionExpirationDate;
        user.RegistrationCode = request.RegistrationCode ?? user.RegistrationCode;
        user.Identifier = request.Identifier ?? user.Identifier;
        user.IsVerified = request.IsVerified ?? user.IsVerified;
        user.IsActive = request.IsActive ?? user.IsActive;

        if (request.Roles is not null)
        {
            var roles = await FindRolesAsync(request.Roles, cancellationToken);
            user.Roles.Clear();
            foreach (var role in roles)
            {
                user.Roles.Add(role);
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        return user.ToDetails();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var user = await db.Users.FindAsync([id], cancellationToken) ?? throw UserNotFound(id);

        db.Users.Remove(user);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<User> Filter(IQueryable<User> users, UserQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            // Contains() is translated without LIKE wildcards, so % and _ in the search text match literally.
            var term = query.Search.Trim().ToLowerInvariant();
            users = users.Where(user =>
                (user.FirstName + " " + user.LastName).ToLower().Contains(term) ||
                user.Email.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Gender))
        {
            var gender = query.Gender.Trim().ToLowerInvariant();
            users = users.Where(user => user.Gender != null && user.Gender.ToLower() == gender);
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
        {
            var role = query.Role.Trim().ToLowerInvariant();
            users = users.Where(user => user.Roles.Any(r => r.Name.ToLower() == role));
        }

        if (query.IsVerified is bool isVerified)
        {
            users = users.Where(user => user.IsVerified == isVerified);
        }

        if (query.IsActive is bool isActive)
        {
            users = users.Where(user => user.IsActive == isActive);
        }

        return users;
    }

    // Emails are stored trimmed and in lower case, so "Mona@Example.com" and "mona@example.com" are the same user.
    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private async Task EnsureEmailIsFreeAsync(string email, int? exceptUserId, CancellationToken cancellationToken)
    {
        var taken = await db.Users.AnyAsync(user => user.Email == email && user.Id != exceptUserId, cancellationToken);
        if (taken)
        {
            throw new ConflictException($"A user with the email '{email}' already exists.");
        }
    }

    // Finds roles by name. Case and repeated names are ignored; any unknown name fails the request.
    private async Task<List<Role>> FindRolesAsync(IEnumerable<string> names, CancellationToken cancellationToken)
    {
        var requested = names
            .Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // There are only a handful of roles, so matching them in memory is cheap and behaves the same on every database.
        var allRoles = await db.Roles.ToListAsync(cancellationToken);
        var roles = allRoles
            .Where(role => requested.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
            .ToList();
        var unknown = requested
            .Where(name => !roles.Any(role => string.Equals(role.Name, name, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (unknown.Count > 0)
        {
            throw new RequestValidationException("Roles", $"Unknown roles: {string.Join(", ", unknown)}.");
        }

        return roles;
    }

    private static NotFoundException UserNotFound(int id) => new($"User with ID {id} was not found.");
}
