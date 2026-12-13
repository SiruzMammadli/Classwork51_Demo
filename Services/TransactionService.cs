
namespace Demo.Services;

public sealed class TransactionService(AppDbContext db)
{
    public async Task<TransactionResponse?> CreateAsync(Guid userId, CreateTransactionRequest request, CancellationToken ct)
    {
        var wallet = await db.Wallets.FirstOrDefaultAsync(w => w.Id == request.WalletId && w.UserId == userId, ct);
        var category = await db.Categories.FindAsync([request.CategoryId], ct);

        if (wallet is null || category is null)
            return null;

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var transaction = new Transaction
        {
            WalletId = wallet.Id,
            CategoryId = category.Id,
            Amount = request.Amount,
            Note = request.Note,
            OccurredOn = request.OccurredOn
        };
        db.Transactions.Add(transaction);

        wallet.Balance += category.Type == TransactionType.Income ? request.Amount : -request.Amount;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new TransactionResponse(
            transaction.Id,
            wallet.Id,
            category.Id,
            transaction.Amount,
            category.Type,
            transaction.Note,
            transaction.OccurredOn);
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(CancellationToken ct) =>
        await db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Type))
            .ToListAsync(ct);
}
