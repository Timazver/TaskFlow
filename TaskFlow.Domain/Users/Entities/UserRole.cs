namespace TaskFlow.Domain.Users.Entities;

public enum UserRole
{
    Admin,
    User
}

internal static class RoleExtension
{
    public static string GetAuthority(this UserRole role)
    {
        return role switch
        {
            UserRole.Admin => "ADMIN",
            UserRole.User => "USER",
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
        };
    }
}