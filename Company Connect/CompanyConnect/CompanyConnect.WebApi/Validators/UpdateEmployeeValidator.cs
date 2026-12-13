using CompanyConnect.Core.Domain.Entities;
using CompanyConnect.Core.Domain.RepositoryContracts;
using CompanyConnect.Core.Dto;
using FluentValidation;
using FluentValidation.Results;

namespace CompanyConnect.WebApi.Validators;

public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeValidator(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;

        RuleFor(e => e)
            .Must(e =>
                !string.IsNullOrWhiteSpace(e.FirstName) ||
                !string.IsNullOrWhiteSpace(e.LastName) ||
                !string.IsNullOrWhiteSpace(e.Email) ||
                !string.IsNullOrWhiteSpace(e.PhoneNumber) ||
                !string.IsNullOrWhiteSpace(e.Department) ||
                !string.IsNullOrWhiteSpace(e.JobTitle) ||
                e.HireDate.HasValue ||
                e.Salary.HasValue)
            .WithMessage("At least one field must be provided for updating.");

        RuleFor(e => e.FirstName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(e => e.LastName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(e => e.Email)
            .EmailAddress()
            .CustomAsync(async (email, context, cancellationToken) =>
            {
                int employeeId = (int)context.RootContextData["EmployeeId"];

                bool result = await _employeeRepository
                    .IsEmployeeDuplicateAsync(email, employeeId);

                if (result)
                {
                    context.AddFailure(new ValidationFailure(
                        nameof(Employee.Email),
                        "An employee with this email already exists.")
                    {
                        ErrorCode = "409"
                    });
                }
            })
            .When(e => !string.IsNullOrWhiteSpace(e.Email));

        RuleFor(e => e.PhoneNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(e => e.JobTitle)
            .NotEmpty();

        RuleFor(e => e.Salary)
            .GreaterThanOrEqualTo(0);
    }
}