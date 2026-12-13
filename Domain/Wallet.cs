namespace Demo.Domain;

public sealed class Wallet
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public WalletType Type { get; set; }
    public decimal Balance { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
}
