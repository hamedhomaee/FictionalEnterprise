namespace CompanyConnect.Core.Dto;

public sealed record SearchEmployeeDto(
    string? SearchField,
    string SearchTerm);