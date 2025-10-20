using Microsoft.AspNetCore.Mvc;
using ProjetoAda.Api.Application.DTOs;
using ProjetoAda.Api.Application.Services;

namespace ProjetoAda.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;


    //Construtor recebe instância do serviço de funcionarios via construtor
    public EmployeesController(IEmployeeService service) => _service = service; //Dependência injetada

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeReadDto>>> GetAll(CancellationToken ct) //Ct é um token injetado pelo ASP.net core para cancelar requisição e não prejudicar o desempenho da aplicação
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeReadDto>> GetById(int id, CancellationToken ct)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeReadDto>> Create([FromBody] EmployeeCreateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var (created, employee, error) = await _service.CreateAsync(dto, ct);
        if (!created) return Conflict(new { message = error });
        return CreatedAtAction(nameof(GetById), new { id = employee!.Id }, employee);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeReadDto>> Update(int id, [FromBody] EmployeeUpdateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var (updated, employee, error) = await _service.UpdateAsync(id, dto, ct);
        if (!updated) return error == "Funcionário não encontrado." ? NotFound() : Conflict(new { message = error });
        return Ok(employee);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}
