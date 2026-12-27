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

    [HttpGet("inativos"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Inativos() =>
        Ok((await Db.Alimentos.AsNoTracking()
            .Where(a => a.Idestabelecimento == Org && a.Ativo != true).ToListAsync()).Select(Saida));

    [HttpPut("{id:int}/reativar"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Reativar(int id)
    {
        var e = await Db.Alimentos.SingleOrDefaultAsync(a =>
            a.Idalimento == id && a.Idestabelecimento == Org);
        if (e == null) return NotFound();
        if (!await Db.Categoria.AnyAsync(c => c.Idcategoria == e.Idcategoria &&
            c.Idestabelecimento == Org && c.Ativo == true))
            return Conflict("A categoria está inativa. Não é possível reativar este alimento.");
        e.Ativo = true;
        await Db.SaveChangesAsync();
        return Ok(Saida(e));
    }

    [HttpPost, Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Criar(Entrada x)
    {

        if (
            string.IsNullOrWhiteSpace(x.Nome)
            || x.Nome.Trim().Length > 150
            || string.IsNullOrWhiteSpace(x.UnidadeMedida)
            || x.UnidadeMedida.Trim().ToUpperInvariant() is not ("KG" or "G" or "L" or "ML" or "UN")
            || x.PrecoUnitario < 0 || x.PrecoUnitario > 99999999.9999m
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

        var existente = await Db.Alimentos.SingleOrDefaultAsync(a =>
            a.Idestabelecimento == Org && a.Nome == x.Nome.Trim());
        if (existente != null)
            return Conflict(existente.Ativo == true
                ? "Já existe um alimento com este nome. Edite o cadastro existente."
                : "Este nome pertence a um alimento inativo. Reative o alimento na lista abaixo.");

        var e = new Alimento
        {
            Idestabelecimento = Org,
            TipoOrg = "ESTABELECIMENTO",
            TipoItem = "ALIMENTO",
            Ativo = true,
        };
        e.Nome = x.Nome.Trim();
        e.Idcategoria = x.CategoriaId;
        e.UnidadeMedida = x.UnidadeMedida.Trim().ToUpperInvariant();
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
        if (e == null) return NotFound();

        if (
            string.IsNullOrWhiteSpace(x.Nome)
            || x.Nome.Trim().Length > 150
            || string.IsNullOrWhiteSpace(x.UnidadeMedida)
            || x.UnidadeMedida.Trim().ToUpperInvariant() is not ("KG" or "G" or "L" or "ML" or "UN")
            || x.PrecoUnitario < 0 || x.PrecoUnitario > 99999999.9999m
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

        if (await Db.Alimentos.AnyAsync(a => a.Idestabelecimento == Org &&
            a.Idalimento != id && a.Nome == x.Nome.Trim()))
            return Conflict("Já existe outro alimento com este nome.");
        e.Nome = x.Nome.Trim();
        e.Idcategoria = x.CategoriaId;
        e.UnidadeMedida = x.UnidadeMedida.Trim().ToUpperInvariant();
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
