
namespace Demo.Services;

public sealed class ReportService(AppDbContext db)
{
    public async Task<IReadOnlyList<MonthlyCategoryReportItem>> GetMonthlyAsync(Guid userId, int year, CancellationToken ct)
    {
        var start = new DateOnly(year, 1, 1);
        var end = start.AddYears(1);

        // ponytail: EF cannot translate DateOnly.Year/Month inside GroupBy keys, so SQL groups by day+category
        // and the monthly rollup happens in memory. Upgrade path: SQL-side grouping if rows get large.
        var daily = await db.Transactions
            .Where(t => t.Wallet.UserId == userId && t.OccurredOn >= start && t.OccurredOn < end)
            .GroupBy(t => new { t.OccurredOn, CategoryName = t.Category.Name, CategoryType = t.Category.Type })
            .Select(g => new { g.Key.OccurredOn, g.Key.CategoryName, g.Key.CategoryType, Total = g.Sum(t => t.Amount) })
            .ToListAsync(ct);

        return daily
            .GroupBy(r => new { r.OccurredOn.Year, r.OccurredOn.Month, r.CategoryName, r.CategoryType })
            .Select(g => new MonthlyCategoryReportItem(
                g.Key.Year,
                g.Key.Month,
                g.Key.CategoryName,
                g.Key.CategoryType,
                g.Sum(r => r.Total)))
            .OrderBy(r => r.Month)
            .ThenBy(r => r.CategoryName)
            .ToList();
    }
}
