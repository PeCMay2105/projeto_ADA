using Microsoft.EntityFrameworkCore;
using ProjetoAda.Api.Domain.Entities;
using ProjetoAda.Api.Domain.Interfaces;
using ProjetoAda.Api.Infrastructure.Data;

namespace ProjetoAda.Api.Infrastructure.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext ctx) : base(ctx) { }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default)
    {
        var query = _ctx.Employees.AsNoTracking().Where(e => e.Email == email); //Query sql para verificar se email existe
        if (excludeId.HasValue)
            query = query.Where(e => e.Id != excludeId.Value); // Essa validação é para quando for atualizar um funcionário, para não considerar o próprio email dele como duplicado
        return await query.AnyAsync(ct);
    }
}
