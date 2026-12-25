using CsvAuditor.Application.DTOs;
using CsvAuditor.Application.Services;
using CsvAuditor.Domain.Entities;
using CsvAuditorMcp.Tests.Fakes;

namespace CsvAuditorMcp.Tests.Application;

public class AuditorServiceTests
{
    [Fact]
    public void SummarizeStatement_ShouldCalculateCorrectTotals()
    {
        // Arrange
        List<Transaction> transactions =
        [
            new Transaction
            {
                Description = "Salary",
                Category = "Income",
                Amount = 100_000m
            },
            new Transaction
            {
                Description = "House Rent",
                Category = "Rent",
                Amount = -25_000m
            },
            new Transaction
            {
                Description = "Lunch",
                Category = "Food",
                Amount = -5000m
            }
        ];

        var reader = new FakeStatementReader(transactions);
        var service = new AuditorService(reader);
        
        // Act
        var result = service.SummarizeStatement("test.csv");
        
        // Assert
        Assert.Equal(3, result.TransactionCount);
        Assert.Equal(100_000m, result.TotalIncome);
        Assert.Equal(30_000m, result.TotalExpenses);
        Assert.Equal(70_000m, result.NetBalance);

        List<CategoryExpense> expectedExpenses =
            [
                new CategoryExpense("Rent", 25_000m),
                new CategoryExpense("Food", 5000m)
            ];
        
        Assert.Equal(expectedExpenses, result.ExpensesByCategory);

    }
    
    [Fact]
    public void FindDuplicates_ShouldReturnCorrectDuplicateReport()
    {
        // Arrange
        List<Transaction> transactions =
        [
            new Transaction
            {
                Date = new DateOnly(2026, 10, 1),
                Description = "Keells",
                Category = "Groceries",
                Amount = -5000m
            },
            new Transaction
            {
                Date = new DateOnly(2026, 10, 1),
                Description = "Keells",
                Category = "Groceries",
                Amount = -5000m
            },
            new Transaction
            {
                Date = new DateOnly(2026, 10, 2),
                Description = "KFC",
                Category = "Food",
                Amount = -2500m
            },
            new Transaction
            {
                Date = new DateOnly(2026, 10, 2),
                Description = "KFC",
                Category = "Food",
                Amount = -2500m
            },
            new Transaction
            {
                Date = new DateOnly(2026, 10, 3),
                Description = "Salary",
                Category = "Income",
                Amount = 100_000m
            }
        ];
        var reader = new FakeStatementReader(transactions);
        var service = new AuditorService(reader);
        
        // Act
        var result = service.FindDuplicates("test.csv");
        
        // Assert
        Assert.Equal(2, result.DuplicateGroupCount);
        
        List<DuplicateGroup> expectedDuplicates =
        [
            new DuplicateGroup(
                new DateOnly(2026, 10, 1),
                "Keells",
                -5000m,
                2),

            new DuplicateGroup(
                new DateOnly(2026, 10, 2),
                "KFC",
                -2500m,
                2)
        ];
        
        Assert.Equal(expectedDuplicates, result.Duplicates);
    }
}