
namespace Demo.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class TransactionsController(TransactionService transactions) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(CreateTransactionRequest request, CancellationToken ct)
    {
        var result = await transactions.CreateAsync(User.GetUserId(), request, ct);
        return result is null ? NotFound("Pulqabı və ya kateqoriya tapılmadı.") : Ok(result);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetCategories(CancellationToken ct) =>
        Ok(await transactions.GetCategoriesAsync(ct));
}
