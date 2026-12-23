using System.Globalization;
using CsvHelper;
using CsvAuditor.Application.Interfaces;
using CsvAuditor.Domain.Entities;

namespace CsvAuditor.Infrastructure.Csv;

public sealed class CsvStatementReader : IStatementReader
{
    private const string approvedDirectory =
        @"G:\Playground\CsvAuditor\CsvAuditor\ApprovedStatements";
    
    public IReadOnlyList<Transaction> ReadTransactions(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        if (Path.GetFileName(fileName) != fileName ||
            fileName.IndexOfAny(
                Path.GetInvalidFileNameChars()) >= 0 ||
            !string.Equals(
                Path.GetExtension(fileName),
                ".csv",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid CSV file name.");
        }

        var filePath = Path.Combine(
            approvedDirectory,
            fileName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Statement not found.");
        }

        if (File.GetAttributes(filePath)
            .HasFlag(FileAttributes.ReparsePoint))
        {
            throw new UnauthorizedAccessException(
                "Linked files are not allowed.");
        }

        using var reader = new StreamReader(filePath);

        using var csv = CsvReader.FromFile(filePath);

        return csv.GetRecords<Transaction>().ToList();
    }
}