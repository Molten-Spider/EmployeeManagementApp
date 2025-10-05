namespace EmployeeManagementApp.Models;

public class Employee
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public DateTime JoiningDate { get; set; }

    public string FullName() => string.IsNullOrEmpty(MiddleName) ? $"{FirstName} {LastName}" : $"{FirstName} {MiddleName} {LastName}";

    public int YearsOfExperience() => (int)((DateTime.Now - JoiningDate).TotalDays / 365.25);
}
