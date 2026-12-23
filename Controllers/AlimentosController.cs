using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/alimentos")]
public class AlimentosController(AppDbContext db) : OperacionalBase(db)
{
    public record Entrada(
        string Nome,
        int CategoriaId,
        string UnidadeMedida,
        decimal PrecoUnitario
    );

    private IQueryable<Alimento> Consulta() =>
        Db.Alimentos.Where(e => e.Idestabelecimento == Org && (e.Ativo == true));

    private static object Saida(Alimento e) =>
        new
        {
            id = e.Idalimento,
            e.Nome,
            categoriaId = e.Idcategoria,
            e.UnidadeMedida,
            precoUnitario = e.PrecoVenda,
        };

    [HttpGet, Authorize(Policy = "Producao.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Consulta().AsNoTracking().ToListAsync()).Select(Saida));

    [HttpPost, Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Criar(Entrada x)
    {

        if (
            string.IsNullOrWhiteSpace(x.Nome)
            || string.IsNullOrWhiteSpace(x.UnidadeMedida)
            || x.PrecoUnitario < 0
            || !await Db.Categoria.AnyAsync(c =>
                c.Idcategoria == x.CategoriaId
                && c.Idestabelecimento == Org
                && c.Ativo == true
            )
        )
        {
            return BadRequest(
                "Nome, unidade de medida, preço ou categoria inválidos."
            );
        }

        var e = new Alimento
        {
            Idestabelecimento = Org,
            TipoOrg = "ESTABELECIMENTO",
            TipoItem = "ALIMENTO",
            Ativo = true,
        };
        e.Nome = x.Nome.Trim();
        e.Idcategoria = x.CategoriaId;
        e.UnidadeMedida = x.UnidadeMedida.Trim();
        e.PrecoVenda = x.PrecoUnitario;
        Db.Add(e);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpPut("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Atualizar(int id, Entrada x)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idalimento == id);

        if (
            string.IsNullOrWhiteSpace(x.Nome)
            || string.IsNullOrWhiteSpace(x.UnidadeMedida)
            || x.PrecoUnitario < 0
            || !await Db.Categoria.AnyAsync(c =>
                c.Idcategoria == x.CategoriaId
                && c.Idestabelecimento == Org
                && c.Ativo == true
            )
        )
        {
            return BadRequest(
                "Nome, unidade de medida, preço ou categoria inválidos."
            );
        }

        e.Nome = x.Nome.Trim();
        e.Idcategoria = x.CategoriaId;
        e.UnidadeMedida = x.UnidadeMedida.Trim();
        e.PrecoVenda = x.PrecoUnitario;
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idalimento == id);
        if (e == null)
            return NotFound();
        e.Ativo = false;
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
