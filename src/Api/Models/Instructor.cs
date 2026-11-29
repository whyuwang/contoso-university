namespace ContosoUniversity.Api.Models;

public class Instructor : Person
{
    public DateOnly HireDate { get; set; }
    public ICollection<Course> Courses { get; set; } = [];
    public OfficeAssignment? OfficeAssignment { get; set; }
}