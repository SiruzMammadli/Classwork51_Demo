namespace Demo.Domain;

public sealed class Transaction
{
    public Guid Id { get; set; }
    public Guid WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public DateOnly OccurredOn { get; set; }
}
