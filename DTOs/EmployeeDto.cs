using mapper_lab.Models;

namespace mapper_lab.DTOs;

public static class EmployeeMappingExtensions
{
    public static EmployeeDto ToDto(this Employee employee)
    {
        return new EmployeeDto(
            Id: employee.Id,
            FullName: $"{employee.FirstName} {employee.LastName}",
            DateOfBirthStr: employee.DateOfBirth.ToString("dd-MM-yyyy"),
            Department: employee.Department
        );
    }

}