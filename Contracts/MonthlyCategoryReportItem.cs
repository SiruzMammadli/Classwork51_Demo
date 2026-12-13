
namespace Demo.Contracts;

public sealed record MonthlyCategoryReportItem(
    int Year,
    int Month,
    string CategoryName,
    TransactionType Type,
    decimal Total);
