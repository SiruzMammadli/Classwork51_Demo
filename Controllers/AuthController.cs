
namespace Demo.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        HttpContext.User.GetUserId();
        var result = await auth.RegisterAsync(request, ct);
        return result is null ? Conflict("Bu email artıq qeydiyyatdadır.") : Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request, ct);
        return result is null ? Unauthorized() : Ok(result);
    }
}
