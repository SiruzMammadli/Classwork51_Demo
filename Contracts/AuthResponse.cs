namespace Demo.Contracts;

public sealed record AuthResponse(string Token, DateTimeOffset ExpiresAt);
