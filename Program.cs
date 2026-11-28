using mapper_lab.DTOs;
using mapper_lab.Models;

namespace mapper_lab;

class Program
{
    static void Main(string[] args)
    {
        var employee = new Employee
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Department = "IT"
        };

        var employeeDto = employee.ToDto();

        Console.WriteLine(employeeDto);

        var benefit = new Benefit
        {
            Id = 1,
            Name = "Health Insurance",
            Description = "Coverage for medical expenses"
        };

        var benefitDto = benefit.ToDto();

        Console.WriteLine(benefitDto);
    }
}