using Microsoft.EntityFrameworkCore;
using ProjetoAda.Api.Infrastructure.Data;
using ProjetoAda.Api.Infrastructure.Database;
using ProjetoAda.Api.Infrastructure.Repositories;
using ProjetoAda.Api.Domain.Interfaces;
using ProjetoAda.Api.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DbContextFactory (instância específica para conexão com o banco)
builder.Services.AddDbContextFactory<AppDbContext>();
builder.Services.AddSingleton<IAppDbContextFactory, AppDbContextFactory>();

// DI de Repositórios e Serviços
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>(); // O fato de ser scoped implica em maior consistencia de dados, mas poderia ser transient dependendo do caso
// @ Kiev -- Acha que seria melhor colocar como transient?
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // habilite se desejar
app.MapControllers();
app.Run();
