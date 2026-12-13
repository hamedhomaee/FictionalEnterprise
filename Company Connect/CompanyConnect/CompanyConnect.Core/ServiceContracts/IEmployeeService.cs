using CompanyConnect.Core.Domain.Entities;

namespace CompanyConnect.Core.ServiceContracts;

public interface IEmployeeService
{
    public Task AddEmployeeAsync(Employee employee, CancellationToken cancellationToken);
    public Task<Employee?> GetEmployeeByIdAsync(int id);
    public Task UpdateEmployeeAsync(Employee employee, CancellationToken cancellationToken);
    public Task<IReadOnlyList<Employee>> GetEmployeesPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);
    public Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken);
}