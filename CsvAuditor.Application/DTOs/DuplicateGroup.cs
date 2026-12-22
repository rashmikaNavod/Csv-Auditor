namespace CsvAuditor.Application.DTOs;

public record DuplicateGroup(
    DateOnly Date,
    string Description,
    decimal Amount,
    int Count);