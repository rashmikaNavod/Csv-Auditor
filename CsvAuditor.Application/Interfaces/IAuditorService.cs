using CsvAuditor.Application.DTOs;

namespace CsvAuditor.Application.Interfaces;

public interface IAuditorService
{
    StatementSummary SummarizeStatement(string fileName);

    DuplicateReport FindDuplicates(string fileName);
}