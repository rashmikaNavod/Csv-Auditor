using CsvHelper;

namespace CsvAuditor.Domain.Entities;

[CsvRecord]
public sealed partial class Transaction
{
    public DateOnly Date { get; init; }

    public string Description { get; init; } = "";

    public string Category { get; init; } = "";

    public decimal Amount { get; init; }

    public bool IsIncome => Amount > 0;

    public bool IsExpense => Amount < 0;
}