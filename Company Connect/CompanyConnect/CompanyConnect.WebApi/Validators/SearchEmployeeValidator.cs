using CompanyConnect.Core.Dto;
using FluentValidation;

namespace CompanyConnect.WebApi.Validators;

public class SearchEmployeeValidator : AbstractValidator<SearchEmployeeDto>
{
    public SearchEmployeeValidator()
    {
        RuleFor(s => s.SearchTerm)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}