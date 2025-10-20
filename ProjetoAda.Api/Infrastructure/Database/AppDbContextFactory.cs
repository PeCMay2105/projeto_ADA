using Microsoft.EntityFrameworkCore;
using ProjetoAda.Api.Infrastructure.Data;

namespace ProjetoAda.Api.Infrastructure.Database;

public interface IAppDbContextFactory
{
    AppDbContext Create();
}

public class AppDbContextFactory : IAppDbContextFactory
{
    private readonly IDbContextFactory<AppDbContext> _factory;
    public AppDbContextFactory(IDbContextFactory<AppDbContext> factory) => _factory = factory;
    public AppDbContext Create() => _factory.CreateDbContext();
}
