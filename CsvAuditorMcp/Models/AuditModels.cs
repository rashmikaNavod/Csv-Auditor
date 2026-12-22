using CsvHelper;

namespace CsvAuditorMcp.Models;

[CsvRecord]
public partial class Transaction
{
    public DateOnly Date { get; set; }
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    
}

public record CategoryExpense(string Category, decimal Amount);

public record StatementSummary(
    int TransactionCount,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal NetBalance,
    IReadOnlyList<CategoryExpense> ExpensesByCategory);

public record DuplicateGroup(
    DateOnly Date,
    string Description,
    decimal Amount,
    int Count);

public record DuplicateReport(
    int DuplicateGroupCount,
    IReadOnlyList<DuplicateGroup> Duplicates);
