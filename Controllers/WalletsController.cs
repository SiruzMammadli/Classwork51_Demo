
namespace Demo.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class WalletsController(WalletService wallets) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WalletResponse>>> GetAll(CancellationToken ct) =>
        Ok(await wallets.GetAllAsync(User.GetUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<WalletResponse>> Create(CreateWalletRequest request, CancellationToken ct) =>
        Ok(await wallets.CreateAsync(User.GetUserId(), request, ct));
}
