
namespace Demo.Services;

public sealed class WalletService(AppDbContext db)
{
    public async Task<IReadOnlyList<WalletResponse>> GetAllAsync(Guid userId, CancellationToken ct) =>
        await db.Wallets
            .Where(w => w.UserId == userId)
            .Select(w => new WalletResponse(w.Id, w.Name, w.Type, w.Balance))
            .ToListAsync(ct);

    public async Task<WalletResponse> CreateAsync(Guid userId, CreateWalletRequest request, CancellationToken ct)
    {
        var wallet = new Wallet
        {
            UserId = userId,
            Name = request.Name,
            Type = request.Type,
            Balance = request.InitialBalance
        };

        db.Wallets.Add(wallet);
        await db.SaveChangesAsync(ct);

        return new WalletResponse(wallet.Id, wallet.Name, wallet.Type, wallet.Balance);
    }
}
