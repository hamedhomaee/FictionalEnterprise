using CompanyConnect.Core.Domain.Entities;

namespace CompanyConnect.Core.Domain.RepositoryContracts;

public interface IEmployeeRepository
{
    public Task<Employee?> GetEmployeeAsync(int employeeId); 
    public Task<IReadOnlyList<Employee>> GetEmployeesPagedAsync(
        int pageNumber, 
        int pageSize,
        CancellationToken cancellationToken); 
    public Task AddEmployeeAsync(Employee employee, CancellationToken cancellationToken); 
    public Task UpdateEmployeeAsync(Employee employee, CancellationToken cancellationToken); 
    public Task DeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken);
    public Task<bool> IsEmployeeDuplicateAsync(string email, int excludedEmployeeId = 0);
}