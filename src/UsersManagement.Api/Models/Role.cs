using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Api.Models;

public class Role
{
    public int Id { get; set; }

    [MaxLength(100)]
    public required string Name { get; set; }

    public ICollection<User> Users { get; set; } = [];
}
