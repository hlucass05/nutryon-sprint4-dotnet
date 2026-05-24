using Microsoft.AspNetCore.Mvc;
using Nutryon.Api.Models;
using Nutryon.Application.Users;

namespace Nutryon.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly CreateUsuarioUseCase _create;
    private readonly UpdateUsuarioUseCase _update;
    private readonly DeleteUsuarioUseCase _delete;
    private readonly ListUsuariosUseCase _list;

    public UsuariosController(
        CreateUsuarioUseCase create,
        UpdateUsuarioUseCase update,
        DeleteUsuarioUseCase delete,
        ListUsuariosUseCase list)
        => (_create, _update, _delete, _list) = (create, update, delete, list);

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sort = "asc",
        [FromQuery] string? nome = null,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var todos = await _list.Handle(ct);

        if (!string.IsNullOrWhiteSpace(nome))
            todos = todos.Where(u => u.NomeUsuario.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();

        todos = (sort?.ToLower() == "desc")
            ? todos.OrderByDescending(u => u.NomeUsuario).ToList()
            : todos.OrderBy(u => u.NomeUsuario).ToList();

        var total = todos.Count;
        var itens = todos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        var itensComLinks = itens.Select(u => new
        {
            u.IdUsuario,
            u.NomeUsuario,
            u.Email,
            _links = new
            {
                self = new { href = $"/api/usuarios/{u.IdUsuario}", method = "GET" },
                update = new { href = $"/api/usuarios/{u.IdUsuario}", method = "PUT" },
                delete = new { href = $"/api/usuarios/{u.IdUsuario}", method = "DELETE" }
            }
        });

        var result = new PagedResult<object>
        {
            Items = itensComLinks,
            Page = page,
            PageSize = pageSize,
            TotalItems = total,
            _links = new
            {
                self = new { href = $"/api/usuarios?page={page}&pageSize={pageSize}" },
                next = new { href = $"/api/usuarios?page={page + 1}&pageSize={pageSize}" },
                prev = page > 1 ? new { href = $"/api/usuarios?page={page - 1}&pageSize={pageSize}" } : null
            }
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UsuarioCreateDto dto, CancellationToken ct)
    {
        var id = await _create.Handle(dto, ct);
        return CreatedAtAction(nameof(Post), new { id }, new { id });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Put(long id, [FromBody] UsuarioUpdateDto dto, CancellationToken ct)
    {
        await _update.Handle(id, dto, ct);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _delete.Handle(id, ct);
        return NoContent();
    }
}