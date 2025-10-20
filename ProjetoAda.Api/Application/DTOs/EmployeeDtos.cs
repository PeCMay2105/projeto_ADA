using System.ComponentModel.DataAnnotations;

namespace ProjetoAda.Api.Application.DTOs;

public record EmployeeReadDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    decimal Salary,
    string Department
);

public class EmployeeCreateDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = default!;
    [Required, MaxLength(100)]
    public string LastName { get; set; } = default!;
    [Required, MaxLength(200), EmailAddress]
    public string Email { get; set; } = default!;
    public decimal Salary { get; set; }
    [Required, MaxLength(120)]
    public string Department { get; set; } = default!;
}

public class EmployeeUpdateDto : EmployeeCreateDto { }
