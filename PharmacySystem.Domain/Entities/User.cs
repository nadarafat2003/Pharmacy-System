
using PharmacySystem.Domain.Enums;
namespace PharmacySystem.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = default!;

    public string UserName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string PasswordHash { get; set; } = default!;

    public UserRoles Role { get; set; } = UserRoles.Cashier;

}