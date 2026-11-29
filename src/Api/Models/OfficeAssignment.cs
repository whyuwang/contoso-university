using System.ComponentModel.DataAnnotations;

namespace ContosoUniversity.Api.Models;

public class OfficeAssignment
{
    [Key]
    public int InstructorId { get; set; }
    [MaxLength(50)]
    public required string Location { get; set; }
    public Instructor Instructor { get; set; } = null!;
}