namespace ProyectoConciliacion.Domain.Users;

/// <summary>A collaborator who signs in to the application.</summary>
public sealed class User
{
    public const int UsernameMaxLength = 50;
    public const int FullNameMaxLength = 150;
    public const int PasswordHashMaxLength = 256;

    private User()
    {
        Username = string.Empty;
        FullName = string.Empty;
        PasswordHash = string.Empty;
    }

    /// <param name="passwordHash">
    /// The hash of the password, never the password itself. Hashing happens outside the domain.
    /// </param>
    public User(string username, string fullName, string passwordHash)
    {
        Username = Guard.RequiredText(username, UsernameMaxLength, nameof(username));
        FullName = Guard.RequiredText(fullName, FullNameMaxLength, nameof(fullName));
        PasswordHash = Guard.RequiredText(passwordHash, PasswordHashMaxLength, nameof(passwordHash));
    }

    public int Id { get; private set; }

    public string Username { get; private set; }

    public string FullName { get; private set; }

    public string PasswordHash { get; private set; }
}
