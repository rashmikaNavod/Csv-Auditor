namespace CsvAuditor.Application.DTOs;

public record StatementSummary(
    int TransactionCount,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal NetBalance,
    IReadOnlyList<CategoryExpense> ExpensesByCategory);