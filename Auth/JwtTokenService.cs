
namespace Demo.Auth;

public sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider clock)
{
    private JwtOptions Settings => options.Value;

    public AuthResponse Create(User user)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(Settings.ExpiresMinutes);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Settings.Key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            Settings.Issuer,
            Settings.Audience,
            claims,
            now.UtcDateTime,
            expires.UtcDateTime,
            credentials);

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
