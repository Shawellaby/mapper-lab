namespace mapper_lab.Models;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Department { get; set; }
}

public record EmployeeDto(int Id, string FullName, string DateOfBirthStr, string Department);