using System.ComponentModel;
using CsvAuditor.Application.DTOs;
using CsvAuditor.Application.Interfaces;
using ModelContextProtocol.Server;

namespace CsvAuditorMcp.Tools;

[McpServerToolType]
public sealed class AuditTools(
    IAuditorService auditorService)
{
    [McpServerTool(Name = "summarize_statement")]
    [Description(
        "Calculate income, expenses, net balance " +
        "and category expenses from a CSV statement.")]
    public StatementSummary SummarizeStatement(
        [Description("CSV file name, for example sample_bank.csv")]
        string fileName)
    {
        return auditorService.SummarizeStatement(fileName);
    }

    [McpServerTool(Name = "find_duplicates")]
    [Description(
        "Find potential duplicate transactions " +
        "with matching date, description and amount.")]
    public DuplicateReport FindDuplicates(
        [Description("CSV file name, for example sample_bank.csv")]
        string fileName)
    {
        return auditorService.FindDuplicates(fileName);
    }
}