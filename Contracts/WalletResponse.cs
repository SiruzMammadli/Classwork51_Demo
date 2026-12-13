
namespace Demo.Contracts;

public sealed record WalletResponse(Guid Id, string Name, WalletType Type, decimal Balance);
