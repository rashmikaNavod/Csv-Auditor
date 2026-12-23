using CsvAuditor.Domain.Entities;

namespace CsvAuditor.Application.Interfaces;

public interface IStatementReader
{
    IReadOnlyList<Transaction> ReadTransactions(string fileName);
}