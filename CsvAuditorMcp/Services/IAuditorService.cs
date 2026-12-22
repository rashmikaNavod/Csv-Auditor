using CsvAuditorMcp.Models;

namespace CsvAuditorMcp.Services;

public interface IAuditorService
{
    StatementSummary SummarizeStatement(string filePath);
}