using System.Net;
using CompanyConnect.Core.Domain.Entities;
using CompanyConnect.IntegrationTests.TestFixtures;
using Microsoft.EntityFrameworkCore;

namespace CompanyConnect.IntegrationTests.ControllersTests;

public class EmployeesControllerTests(
    EmployeesControllerFixture employeesControllerFixture
) : IClassFixture<EmployeesControllerFixture>
{
    #region PrivateRegions
    private readonly EmployeesControllerFixture _employeesControllerFixture = employeesControllerFixture;
    private const string EmployeesEndpoint = "api/employees";
    #endregion

    #region CreateEmployeeAsync
    [Fact]
    public async Task CreateEmployeeAsync_WhenValidEmployeeObjectIsPassed_ShouldAddEmployeeToDatabaseAndReturnSuccessResult()
    {
        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.Created;

            Employee employee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            HttpRequestMessage createEmployeeHttpRequestMessage = new(
                HttpMethod.Post,
                EmployeesEndpoint)
            {
                Content = JsonContent.Create(employee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(createEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert (Since DbContext is used here, multiple assert causes concurrency issues)
            {
                Assert.Equal(expectedValue, actualValue);

                bool exists = await _employeesControllerFixture
                    .ApplicationDbContext
                        .Employees
                            .AnyAsync(e => e.Email == employee.Email);

                Assert.True(exists);
            }
        }
        finally
        {
            await _employeesControllerFixture
                .ApplicationDbContext
                    .Employees.Where(e => e.Email == Constants.FakeEmailAddress)
                        .ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task CreateEmployeeAsync_WhenRequiredFieldAreMissing_ShouldReturnBadRequestResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.BadRequest;

        Employee employee = new()
        {
            FirstName = "Fake First Name",
            LastName = "Fake Last Name",
            Email = "",
            PhoneNumber = Constants.FakePhoneNumber,
            HireDate = DateTime.Now,
            Department = "Fake Department",
            JobTitle = "Fake Job Title",
            Salary = 4000.9M,
            IsEmploymentTerminated = false,
            CreatedAt = DateTime.Now
        };

        HttpRequestMessage createEmployeeHttpRequestMessage = new(
            HttpMethod.Post,
            EmployeesEndpoint)
        {
            Content = JsonContent.Create(employee)
        };

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(createEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WhenEmailAddressIsInvalid_ShouldReturnBadRequestResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.BadRequest;

        Employee employee = new()
        {
            FirstName = "Fake First Name",
            LastName = "Fake Last Name",
            Email = "invalid email address",
            PhoneNumber = Constants.FakePhoneNumber,
            HireDate = DateTime.Now,
            Department = "Fake Department",
            JobTitle = "Fake Job Title",
            Salary = 4000.9M,
            IsEmploymentTerminated = false,
            CreatedAt = DateTime.Now
        };

        HttpRequestMessage createEmployeeHttpRequestMessage = new(
            HttpMethod.Post,
            EmployeesEndpoint)
        {
            Content = JsonContent.Create(employee)
        };

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(createEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task CreateEmployeeAsync_WhenEmailAddressAlreadyExists_ShouldReturnBadRequestResult()
    {
        int fakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.BadRequest;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            fakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            // Create the employee with the same email address
            HttpRequestMessage createEmployeeHttpRequestMessage = new(
                HttpMethod.Post,
                EmployeesEndpoint)
            {
                Content = JsonContent.Create(fakeEmployee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient
                    .SendAsync(createEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);
        }
        finally
        {
            await RemoveFakeEmployeeFromDatabase(fakeEmployeeId);
        }
    }
    #endregion

    #region GetEmployeeAsync
    [Fact]
    public async Task GetEmployeeAsync_WhenEmployeeExists_ShouldReturnOkResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.OK;

        // We have this pre-assumption that employer with ID=1 exists
        HttpRequestMessage getEmployeeHttpRequestMessage = new(
            HttpMethod.Get,
            $"{EmployeesEndpoint}/1");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(getEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task GetEmployeeAsync_WhenEmployeeDoesNotExist_ShouldReturnNotFoundResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.NotFound;

        // We get the last ID and increase it by one to make sure the employee does not exist
        int maxId = await _employeesControllerFixture
            .ApplicationDbContext
                .Employees
                    .MaxAsync(e => (int?)e.Id) ?? 0;

        int nonExistingEmployeeId = maxId + 1;

        HttpRequestMessage getEmployeeHttpRequestMessage = new(
            HttpMethod.Get,
            $"{EmployeesEndpoint}/{nonExistingEmployeeId}");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(getEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task GetEmployeeAsync_WhenIdZeroIsPassed_ShouldReturnBadRequestResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.BadRequest;

        HttpRequestMessage getEmployeeHttpRequestMessage = new(
            HttpMethod.Get,
            $"{EmployeesEndpoint}/0");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(getEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task GetEmployeeAsync_WhenIdIsNegative_ShouldReturnBadRequestResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.BadRequest;

        HttpRequestMessage getEmployeeHttpRequestMessage = new(
            HttpMethod.Get,
            $"{EmployeesEndpoint}/-1");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(getEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }
    #endregion

    #region GetEmployeesAsync
    [Fact]
    public async Task GetEmployeesAsync_WhenAnyEmployeeExists_ShouldReturnOkResult()
    {
        // Arrange
        var expectedValue = HttpStatusCode.OK;

        HttpRequestMessage getEmployeesHttpRequestMessage = new(
            HttpMethod.Get,
            $"{EmployeesEndpoint}");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(getEmployeesHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }
    #endregion

    #region UpdateEmployeeAsync
    [Fact]
    public async Task UpdateEmployeeAsync_WhenPerformedOnExistingEmployeeWithValidData_ShouldReturnNoContentResultAndValuesArePersisted()
    {
        int fakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.NoContent;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            Employee updatedFakeEmployee = new()
            {
                FirstName = "Updated Fake First Name",
                LastName = "Updated Fake Last Name",
                Email = Constants.SecondFakeEmailAddress,
                PhoneNumber = Constants.SecondFakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Updated Fake Department",
                JobTitle = "Updated Fake Job Title",
                Salary = 5000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            fakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            // Update the fake employee
            HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/{fakeEmployeeId}")
            {
                Content = JsonContent.Create(updatedFakeEmployee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);

            // Get the updated employee from the database
            Employee? actualUpdatedEmployee = await _employeesControllerFixture
                .ApplicationDbContext
                    .Employees
                        .AsNoTracking()
                            .FirstOrDefaultAsync(e => e.Id == fakeEmployeeId);

            Assert.True(AreUpdatedValuesPersisted(updatedFakeEmployee, actualUpdatedEmployee!));
        }
        finally
        {
            await RemoveFakeEmployeeFromDatabase(fakeEmployeeId);
        }
    }

    [Fact]
    public async Task UpdateEmployeeAsync_WhenNonExistingIdIsPassed_ShouldReturn404Result()
    {
        // Arrange
        var expectedResult = HttpStatusCode.NotFound;

        Employee expectedEmployee = new()
        {
            FirstName = "Updated Fake First Name",
            LastName = "Updated Fake Last Name",
            Email = Constants.SecondFakeEmailAddress,
            PhoneNumber = Constants.SecondFakePhoneNumber,
            HireDate = DateTime.Now,
            Department = "Updated Fake Department",
            JobTitle = "Updated Fake Job Title",
            Salary = 5000.5M
        };

        // We pass 0 since we are sure no employee with this ID exists
        HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/0")
        {
            Content = JsonContent.Create(expectedEmployee)
        };

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

        var actualResult = response.StatusCode;

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_WhenNegativeIdIsPassed_ShouldReturn400Result()
    {
        // Arrange
        var expectedResult = HttpStatusCode.BadRequest;

        Employee expectedEmployee = new()
        {
            FirstName = "Updated Fake First Name",
            LastName = "Updated Fake Last Name",
            Email = Constants.SecondFakeEmailAddress,
            PhoneNumber = Constants.SecondFakePhoneNumber,
            HireDate = DateTime.Now,
            Department = "Updated Fake Department",
            JobTitle = "Updated Fake Job Title",
            Salary = 5000.5M
        };

        HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/-1")
        {
            Content = JsonContent.Create(expectedEmployee)
        };

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

        var actualResult = response.StatusCode;

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_WhenAnyRequiredFieldIsEmpty_ShouldReturn400Result()
    {
        int fakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.BadRequest;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // We leave the Job Title empty
            Employee updatedFakeEmployee = new()
            {
                FirstName = "Updated Fake First Name",
                LastName = "Updated Fake Last Name",
                Email = Constants.SecondFakeEmailAddress,
                PhoneNumber = Constants.SecondFakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Updated Fake Department",
                JobTitle = "",
                Salary = 5000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            fakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/{fakeEmployeeId}")
            {
                Content = JsonContent.Create(updatedFakeEmployee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);
        }
        finally
        {
            await RemoveFakeEmployeeFromDatabase(fakeEmployeeId);
        }
    }

    [Fact]
    public async Task UpdateEmployeeAsync_WhenEmailAddressNotValid_ShouldReturn400Result()
    {
        int fakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.BadRequest;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            Employee updatedFakeEmployee = new()
            {
                FirstName = "Updated Fake First Name",
                LastName = "Updated Fake Last Name",
                Email = Constants.InvalidEmailAddress,
                PhoneNumber = Constants.SecondFakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Updated Fake Department",
                JobTitle = "Updated Fake Job Title",
                Salary = 5000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            fakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/{fakeEmployeeId}")
            {
                Content = JsonContent.Create(updatedFakeEmployee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);
        }
        finally
        {
            await RemoveFakeEmployeeFromDatabase(fakeEmployeeId);
        }
    }

    [Fact]
    public async Task UpdateEmployeeAsync_WhenProvidedEmailAddressAlreadyExists_ShouldReturn409Result()
    {
        bool shouldSkipFinallyBlock = false;
        int firstFakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.Conflict;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Get email address of an employee that already exists in the database
            // We will update the fakeEmployee with this email address so we get the error
            // We need this scenario because in the application if the email address is equal to 
            // the email address of the person that we actually want to update, this is a valid operation
            Employee? alreadyInDatabaseExistingEmployee = await _employeesControllerFixture
                .ApplicationDbContext
                    .Employees
                        .AsNoTracking()
                            .OrderByDescending(e => e.Id)
                                .FirstOrDefaultAsync();

            if (alreadyInDatabaseExistingEmployee is null)
            {
                shouldSkipFinallyBlock = true;

                throw new Exception("No employee exists in the database.");
            }

            Employee updatedFakeEmployee = new()
            {
                FirstName = "Updated Fake First Name",
                LastName = "Updated Fake Last Name",
                Email = alreadyInDatabaseExistingEmployee.Email,
                PhoneNumber = Constants.SecondFakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Updated Fake Department",
                JobTitle = "Updated Fake Job Title",
                Salary = 5000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            firstFakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            HttpRequestMessage updateEmployeeHttpRequestMessage = new(
                HttpMethod.Put,
                $"{EmployeesEndpoint}/{firstFakeEmployeeId}")
            {
                Content = JsonContent.Create(updatedFakeEmployee)
            };

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(updateEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);
        }
        finally
        {
            if (!shouldSkipFinallyBlock)
            {
                await RemoveFakeEmployeeFromDatabase(firstFakeEmployeeId);
            }
        }
    }
    #endregion

    #region DeleteEmployeeAsync
    [Fact]
    public async Task DeleteEmployeeAsync_WhenValidEmployeeIdIsPassed_ShouldReturnNoContentResultAndEmployeeIsNotInDatabase()
    {
        int fakeEmployeeId = 0;

        try
        {
            // Arrange
            var expectedValue = HttpStatusCode.NoContent;

            Employee fakeEmployee = new()
            {
                FirstName = "Fake First Name",
                LastName = "Fake Last Name",
                Email = Constants.FakeEmailAddress,
                PhoneNumber = Constants.FakePhoneNumber,
                HireDate = DateTime.Now,
                Department = "Fake Department",
                JobTitle = "Fake Job Title",
                Salary = 4000.9M,
                IsEmploymentTerminated = false,
                CreatedAt = DateTime.Now
            };

            // Create the fake employee for the first time
            fakeEmployeeId = await AddFakeEmployeeIntoDatabase(fakeEmployee);

            // Delete the fake employee
            HttpRequestMessage deleteEmployeeHttpRequestMessage = new(
                HttpMethod.Delete,
                $"{EmployeesEndpoint}/{fakeEmployeeId}");

            // Act
            var response = await _employeesControllerFixture
                .HttpClient.SendAsync(deleteEmployeeHttpRequestMessage);

            var actualValue = response.StatusCode;

            // Assert
            Assert.Equal(expectedValue, actualValue);

            // Make sure the employee does not exists in the database
            Employee? deletedEmployee = await _employeesControllerFixture
                .ApplicationDbContext
                    .Employees
                        .AsNoTracking()
                            .FirstOrDefaultAsync(e => e.Id == fakeEmployeeId);

            Assert.Null(deletedEmployee);
        }
        catch
        {
            await RemoveFakeEmployeeFromDatabase(fakeEmployeeId);

            throw new Exception("The endpoint has not deleted the employee.");
        }
    }

    [Fact]
    public async Task DeleteEmployeeAsync_WhenEmployeeDoesNotExistInDatabase_ShouldReturnNoFoundResult()
    {
        int nonExistingEmployeeId = 0;

        // Arrange
        var expectedValue = HttpStatusCode.NotFound;

        // Find the last employee ID
        var lastEmployee = await _employeesControllerFixture
            .ApplicationDbContext
                .Employees
                    .AsNoTracking()
                        .OrderByDescending(e => e.Id)
                            .FirstOrDefaultAsync();

        // Get the ID of an employee that we are sure does not exist in the database
        nonExistingEmployeeId = lastEmployee?.Id + 1 ?? 0;

        // Try deleting the non existing employee
        HttpRequestMessage deleteEmployeeHttpRequestMessage = new(
            HttpMethod.Delete,
            $"{EmployeesEndpoint}/{nonExistingEmployeeId}");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(deleteEmployeeHttpRequestMessage);

        var actualValue = response.StatusCode;

        // Assert
        Assert.Equal(expectedValue, actualValue);
    }

    [Fact]
    public async Task DeleteEmployeeAsync_WhenNegativeIdIsPassed_ShouldReturn400Result()
    {
        // Arrange
        var expectedResult = HttpStatusCode.BadRequest;

        HttpRequestMessage deleteEmployeeHttpRequestMessage = new(
                HttpMethod.Delete,
                $"{EmployeesEndpoint}/-1");

        // Act
        var response = await _employeesControllerFixture
            .HttpClient.SendAsync(deleteEmployeeHttpRequestMessage);

        var actualResult = response.StatusCode;

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }
    #endregion

    #region PrivateMethods
    private async Task<int> AddFakeEmployeeIntoDatabase(Employee employee)
    {
        await _employeesControllerFixture
            .ApplicationDbContext
                .Employees
                    .AddAsync(employee);

        await _employeesControllerFixture
            .ApplicationDbContext
                .SaveChangesAsync();

        return employee.Id;
    }

    private async Task RemoveFakeEmployeeFromDatabase(int id)
    {
        await _employeesControllerFixture
                .ApplicationDbContext
                    .Employees.Where(e => e.Id == id)
                        .ExecuteDeleteAsync();
    }

    private static bool AreUpdatedValuesPersisted(Employee expected, Employee actual)
    {
        return expected.FirstName == actual.FirstName
            && expected.LastName == actual.LastName
            && expected.Email == actual.Email
            && expected.PhoneNumber == actual.PhoneNumber
            && expected.HireDate.Date == actual.HireDate.Date
            && expected.Department == actual.Department
            && expected.Salary == actual.Salary
            && expected.JobTitle == actual.JobTitle
            && actual.UpdatedAt != null;
    }
    #endregion
}