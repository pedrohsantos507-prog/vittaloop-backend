using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/vendas")]
public class VendasController(AppDbContext db) : OperacionalBase(db)
{
    public record Entrada(
        int ProducaoId,
        int AlimentoId,
        decimal Quantidade,
        DateTime Data,
        decimal ValorTotal
    );

    private IQueryable<Vendum> Consulta() =>
        Db.Venda.Where(e => e.Idestabelecimento == Org && (true));

    private static object Saida(Vendum e) =>
        new
        {
            id = e.Idvenda,
            alimentoId = e.Idalimento,
            producaoId = e.Idproducao,
            quantidade = e.QuantidadeVendida,
            data = e.DataVenda.ToString("yyyy-MM-dd"),
            e.ValorTotal,
        };

    [HttpGet, Authorize(Policy = "Vendas.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Consulta().AsNoTracking().ToListAsync()).Select(Saida));

    [HttpPost, Authorize(Policy = "Vendas.Registrar")]
    public async Task<IActionResult> Criar(Entrada x)
    {
        if (
            x.Quantidade <= 0
            || !await AlimentoValido(x.AlimentoId)
            || !await Db.Producaos.AnyAsync(p =>
                p.Idproducao == x.ProducaoId
                && p.Idalimento == x.AlimentoId
                && p.Idestabelecimento == Org
                && p.DataProducao <= x.Data
            )
            || x.ValorTotal < 0
        )
            return BadRequest();
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var e = new Vendum { Idestabelecimento = Org, Idusuario = UsuarioId };
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeVendida = x.Quantidade;
        e.DataVenda = x.Data.Date;
        e.ValorTotal = x.ValorTotal;
        e.ValorUnitario = decimal.Round(x.ValorTotal / x.Quantidade, 4);
        Db.Add(e);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        await tx.CommitAsync();
        return Ok(Saida(e));
    }

    [HttpPut("{id:int}"), Authorize(Policy = "Vendas.Editar")]
    public async Task<IActionResult> Atualizar(int id, Entrada x)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idvenda == id);
        if (e == null)
            return NotFound();
        if (
            x.Quantidade <= 0
            || !await AlimentoValido(x.AlimentoId)
            || !await Db.Producaos.AnyAsync(p =>
                p.Idproducao == x.ProducaoId
                && p.Idalimento == x.AlimentoId
                && p.Idestabelecimento == Org
                && p.DataProducao <= x.Data
            )
            || x.ValorTotal < 0
        )
            return BadRequest();
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeVendida = x.Quantidade;
        e.DataVenda = x.Data.Date;
        e.ValorTotal = x.ValorTotal;
        e.ValorUnitario = decimal.Round(x.ValorTotal / x.Quantidade, 4);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        await tx.CommitAsync();
        return Ok(Saida(e));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "Vendas.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idvenda == id);
        if (e == null)
            return NotFound();
        Db.Remove(e);
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
