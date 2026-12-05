using ContosoUniversity.Api.Data;
using ContosoUniversity.Api.Dtos;
using ContosoUniversity.Api.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Api.Controllers;

public class StudentsController(ApplicationDbContext context) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentListResponse>>> GetStudents(string? sortOrder, string? searchString)
    {
        var query = context.Students.AsQueryable();

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(s => s.LastName),
            "date" => query.OrderBy(s => s.EnrollmentDate),
            "date_desc" => query.OrderByDescending(s => s.EnrollmentDate),
            _ => query.OrderBy(s => s.LastName),
        };

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(s
                => s.LastName.Contains(searchString) || s.FirstName.Contains(searchString));
        }

        var students = await query
            .Select(s => new StudentListResponse(
                s.Id,
                s.LastName,
                s.FirstName,
                s.EnrollmentDate
            ))
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetStudent(int id)
    {
        var student = await context.Students
            .Where(s => s.Id == id)
            .Select(s => new StudentResponse(
                s.Id,
                s.LastName,
                s.FirstName,
                s.EnrollmentDate,
                s.Enrollments.Select(e => new CourseGrade(e.Course.Title, e.Grade)).ToList()
            ))
            .FirstOrDefaultAsync();

        return student == null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponse>> CreateStudent(StudentRequest request)
    {
        var student = new Student
        {
            LastName = request.LastName,
            FirstName = request.FirstName,
            EnrollmentDate = request.EnrollmentDate
        };

        context.Students.Add(student);
        await context.SaveChangesAsync();

        var response = new StudentResponse(
            student.Id,
            student.LastName,
            student.FirstName,
            student.EnrollmentDate,
            []
        );

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, StudentRequest request)
    {
        var student = await context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        student.LastName = request.LastName;
        student.FirstName = request.FirstName;
        student.EnrollmentDate = request.EnrollmentDate;

        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        context.Students.Remove(student);
        await context.SaveChangesAsync();

        return NoContent();
    }
}