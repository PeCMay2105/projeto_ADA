using System.ComponentModel.DataAnnotations;

namespace ProjetoAda.Api.Domain.Entities;

public class Employee
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = default!;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = default!;

    [Required, MaxLength(200), EmailAddress]
    public string Email { get; set; } = default!;


    [Range(0, double.MaxValue)]
    public decimal Salary { get; set; }

    [Required, MaxLength(120)]
    public string Department { get; set; } = default!;
}
