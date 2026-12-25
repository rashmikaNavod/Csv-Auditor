using CsvAuditor.Application.Interfaces;
using CsvAuditor.Domain.Entities;

namespace CsvAuditorMcp.Tests.Fakes;

public sealed class FakeStatementReader(
    IReadOnlyList<Transaction> transactions) : IStatementReader
{
    public IReadOnlyList<Transaction> ReadTransactions(
        string fileName)
    {
        return transactions;
    }
}