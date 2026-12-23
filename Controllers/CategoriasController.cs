using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/categorias")]
public class CategoriasController(AppDbContext db) : OperacionalBase(db)
{
    public record Entrada(string Nome, string? Descricao);

    private IQueryable<Categorium> Consulta() =>
        Db.Categoria.Where(e => e.Idestabelecimento == Org && (e.Ativo == true));

    private static object Saida(Categorium e) =>
        new
        {
            id = e.Idcategoria,
            e.Nome,
            e.Descricao,
        };

    [HttpGet, Authorize(Policy = "Producao.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Consulta().AsNoTracking().ToListAsync()).Select(Saida));

    [HttpPost, Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Criar(Entrada x)
    {
        if (string.IsNullOrWhiteSpace(x.Nome))
            return BadRequest();
        var e = new Categorium
        {
            Idestabelecimento = Org,
            TipoOrg = "ESTABELECIMENTO",
            Ativo = true,
        };
        e.Nome = x.Nome;
        e.Descricao = x.Descricao;
        Db.Add(e);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpPut("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Atualizar(int id, Entrada x)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idcategoria == id);
        if (e == null)
            return NotFound();
        if (string.IsNullOrWhiteSpace(x.Nome))
            return BadRequest();
        e.Nome = x.Nome;
        e.Descricao = x.Descricao;
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idcategoria == id);
        if (e == null)
            return NotFound();
        e.Ativo = false;
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
