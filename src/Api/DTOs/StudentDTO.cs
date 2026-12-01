using System.ComponentModel.DataAnnotations;

using ContosoUniversity.Api.Models;

namespace ContosoUniversity.Api.Dtos;

public record StudentListResponse(
    int Id,
    string LastName,
    string FirstName,
    DateOnly EnrollmentDate
);

public record StudentResponse(
    int Id,
    string LastName,
    string FirstName,
    DateOnly EnrollmentDate,
    IReadOnlyList<CourseGrade> Enrollments
);

public record CourseGrade(string Title, Grade? Grade);

public record StudentRequest(
    [Required][MaxLength(50)] string LastName,
    [Required][MaxLength(50)] string FirstName,
    DateOnly EnrollmentDate
);