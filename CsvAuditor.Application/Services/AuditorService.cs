using CsvAuditor.Application.DTOs;
using CsvAuditor.Application.Interfaces;

namespace CsvAuditor.Application.Services;

public class AuditorService(IStatementReader statementReader) : IAuditorService
{
  
    public StatementSummary SummarizeStatement(string fileName)
    {
        var transactions = statementReader.ReadTransactions(fileName);

        var totalIncome = transactions
            .Where(t => t.IsIncome)
            .Sum(t => t.Amount);

        var totalExpenses = transactions
            .Where(t => t.IsExpense)
            .Sum(t => Math.Abs(t.Amount));
        
        var netBalance = totalIncome - totalExpenses;

        var expensesByCategory = transactions
            .Where(t => t.IsExpense)
            .GroupBy(t => t.Category)
            .Select(group => new CategoryExpense(
                group.Key,
                group.Sum(t => Math.Abs(t.Amount))))
            .OrderByDescending(x => x.Amount)
            .ToList();

        return new StatementSummary(
            transactions.Count,
            totalIncome,
            totalExpenses,
            netBalance,
            expensesByCategory);
    }

    public DuplicateReport FindDuplicates(string fileName)
    {
        var transactions = statementReader.ReadTransactions(fileName);

        var duplicates = transactions
            .GroupBy(t => new
            {
                t.Date,
                t.Description,
                t.Amount
            })
            .Where(group => group.Count() > 1)
            .Select(group => new DuplicateGroup(
                group.Key.Date,
                group.Key.Description,
                group.Key.Amount,
                group.Count()))
            .ToList();

        return new DuplicateReport(
            duplicates.Count,
            duplicates);
    }
}