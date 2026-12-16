using CompanyConnect.Core.Dto;
using FluentValidation;

namespace CompanyConnect.WebApi.Validators;

public class SearchEmployeeValidator : AbstractValidator<SearchEmployeeDto>
{
    public SearchEmployeeValidator()
    {
        RuleFor(s => s.SearchField)
            .NotEmpty()
            .When(s => !string.IsNullOrEmpty(s.SearchField));

        RuleFor(s => s.SearchTerm)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}