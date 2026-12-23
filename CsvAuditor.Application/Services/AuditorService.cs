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

/*
 මෙතැන ඉගෙනගන්න ඕන දේවල්
- Constructor Injection
- Dependency Inversion Principle
- LINQ
- GroupBy
- Select
- Sum
- Separation of Concerns
*/


/*
 * Alternative implementation using Dictionary and foreach.
 * Kept for learning purposes to understand LINQ operations.
 *
 * Where()             -> if (t.IsExpense)
 * GroupBy()           -> Dictionary keys
 * Sum()               -> Accumulate amounts
 * Select()            -> Create CategoryExpense objects
 * OrderByDescending() -> List.Sort()
 */

/*
var categories = new Dictionary<string, decimal>();

foreach (var t in transactions)
{
    if (t.IsExpense)
    {
        if (categories.ContainsKey(t.Category))
        {
            categories[t.Category] += Math.Abs(t.Amount);
        }
        else
        {
            categories.Add(t.Category, Math.Abs(t.Amount));
        }
    }
}
var categoryExpenses = new List<CategoryExpense>();

foreach (var item in categories)
{
    categoryExpenses.Add(
        new CategoryExpense(item.Key, item.Value));
}

categoryExpenses.Sort(
    (a, b) => b.Amount.CompareTo(a.Amount));
            
===============================================================================

var groups = new Dictionary<
    (DateOnly Date, string Description, decimal Amount), int>();

foreach (var t in transactions)
{
    var key = (t.Date, t.Description, t.Amount);

    if (groups.ContainsKey(key))
    {
        groups[key]++;
    }
    else
    {
        groups.Add(key, 1);
    }
}

var duplicates = new List<DuplicateGroup>();

foreach (var group in groups)
{
    if (group.Value > 1)
    {
        duplicates.Add(new DuplicateGroup(
            group.Key.Date,
            group.Key.Description,
            group.Key.Amount,
            group.Value));
    }
}

return new DuplicateReport(
    duplicates.Count,
    duplicates);
    
*/