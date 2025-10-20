using ProjetoAda.Api.Application.DTOs;
using ProjetoAda.Api.Domain.Entities;
using ProjetoAda.Api.Domain.Interfaces;

namespace ProjetoAda.Api.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<EmployeeReadDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.ListAsync(ct);
        return list.Select(ToReadDto).ToList();
    }

    public async Task<EmployeeReadDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var e = await _repo.GetByIdAsync(id, ct);
        return e is null ? null : ToReadDto(e);
    }

    public async Task<(bool created, EmployeeReadDto? employee, string? error)> CreateAsync(EmployeeCreateDto dto, CancellationToken ct = default)
    {
        if (await _repo.EmailExistsAsync(dto.Email, null, ct))
            return (false, null, "E-mail já cadastrado.");

        var entity = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Salary = dto.Salary,
            Department = dto.Department
        };

        await _repo.AddAsync(entity, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, ToReadDto(entity), null);
    }

    public async Task<(bool updated, EmployeeReadDto? employee, string? error)> UpdateAsync(int id, EmployeeUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return (false, null, "Funcionário não encontrado.");

        if (await _repo.EmailExistsAsync(dto.Email, id, ct))
            return (false, null, "E-mail já cadastrado.");

        entity.FirstName = dto.FirstName;
        entity.LastName = dto.LastName;
        entity.Email = dto.Email;
        entity.Salary = dto.Salary;
        entity.Department = dto.Department;

        _repo.Update(entity);
        await _repo.SaveChangesAsync(ct);

        return (true, ToReadDto(entity), null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity is null) return false;
        _repo.Delete(entity);
        await _repo.SaveChangesAsync(ct);
        return true;
    }

    private static EmployeeReadDto ToReadDto(Employee e) =>
        new(e.Id, e.FirstName, e.LastName, e.Email, e.Salary, e.Department);
}
