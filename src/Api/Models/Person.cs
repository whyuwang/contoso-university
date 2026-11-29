using System.ComponentModel.DataAnnotations;

namespace ContosoUniversity.Api.Models;

public abstract class Person : EntityBase
{
    [MaxLength(50)]
    public required string LastName { get; set; }
    [MaxLength(50)]
    public required string FirstName { get; set; }
}