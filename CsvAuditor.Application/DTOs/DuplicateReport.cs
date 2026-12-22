namespace CsvAuditor.Application.DTOs;

public record DuplicateReport(
    int DuplicateGroupCount,
    IReadOnlyList<DuplicateGroup> Duplicates);