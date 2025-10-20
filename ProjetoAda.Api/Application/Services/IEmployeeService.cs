using ProjetoAda.Api.Application.DTOs;

namespace ProjetoAda.Api.Application.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeReadDto>> GetAllAsync(CancellationToken ct = default);
    Task<EmployeeReadDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<(bool created, EmployeeReadDto? employee, string? error)> CreateAsync(EmployeeCreateDto dto, CancellationToken ct = default);
    Task<(bool updated, EmployeeReadDto? employee, string? error)> UpdateAsync(int id, EmployeeUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
