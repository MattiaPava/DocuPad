namespace Features.Notes.Services;

public sealed class CurrentUserContext
{
    // Temporary local profile until authentication is introduced.
    public Guid UserId { get; } = Guid.Parse("00000000-0000-0000-0000-000000000001");
}
