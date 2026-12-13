
namespace Demo.Contracts;

public sealed record CreateTransactionRequest(
    Guid WalletId,
    int CategoryId,
    [Range(0.01, double.MaxValue)] decimal Amount,
    [MaxLength(500)] string? Note,
    DateOnly OccurredOn);
