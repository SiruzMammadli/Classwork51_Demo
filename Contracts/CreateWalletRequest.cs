
namespace Demo.Contracts;

public sealed record CreateWalletRequest(
    [Required, MaxLength(100)] string Name,
    WalletType Type,
    [Range(0, double.MaxValue)] decimal InitialBalance);
