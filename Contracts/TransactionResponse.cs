
namespace Demo.Contracts;

public sealed record TransactionResponse(
    Guid Id,
    Guid WalletId,
    int CategoryId,
    decimal Amount,
    TransactionType Type,
    string? Note,
    DateOnly OccurredOn);
