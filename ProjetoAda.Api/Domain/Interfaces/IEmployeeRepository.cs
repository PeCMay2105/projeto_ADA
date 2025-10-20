using ProjetoAda.Api.Domain.Entities;

namespace ProjetoAda.Api.Domain.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default);
}
