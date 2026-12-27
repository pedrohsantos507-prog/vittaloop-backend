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
        Db.Venda.Where(e => e.Idestabelecimento == Org);

    private static object Saida(Vendum e) =>
        new
        {
            id = e.Idvenda,
            alimentoId = e.Idalimento,
            producaoId = e.Idproducao,
            quantidade = e.QuantidadeVendida,
            data = e.DataVenda.ToString("yyyy-MM-dd"),
            e.ValorTotal,
            e.ValorUnitario,
        };

    [HttpGet, Authorize(Policy = "Vendas.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Consulta().AsNoTracking().ToListAsync()).Select(Saida));

    [HttpPost, Authorize(Policy = "Vendas.Registrar")]
    public async Task<IActionResult> Criar(Entrada x)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var erro = await ValidarLote(x.ProducaoId, x.AlimentoId, x.Quantidade, x.Data);
        if (erro != null)
            return erro;
        var preco = await Db.Alimentos.Where(a => a.Idalimento == x.AlimentoId && a.Idestabelecimento == Org)
            .Select(a => a.PrecoVenda).SingleAsync();
        var total = decimal.Round(preco * x.Quantidade, 2, MidpointRounding.AwayFromZero);
        if (total > 9999999999.99m)
            return BadRequest("Valor total excede o limite permitido.");
        var e = new Vendum { Idestabelecimento = Org, Idusuario = UsuarioId };
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeVendida = x.Quantidade;
        e.DataVenda = x.Data.Date;
        e.ValorTotal = total;
        e.ValorUnitario = preco;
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
        var erro = await ValidarLote(x.ProducaoId, x.AlimentoId, x.Quantidade, x.Data, vendaEditada: id);
        if (erro != null)
            return erro;
        // A edição mantém o preço histórico quando o alimento não muda.
        var preco = e.Idalimento == x.AlimentoId
            ? e.ValorUnitario
            : await Db.Alimentos.Where(a => a.Idalimento == x.AlimentoId && a.Idestabelecimento == Org)
                .Select(a => a.PrecoVenda).SingleAsync();
        var total = decimal.Round(preco * x.Quantidade, 2, MidpointRounding.AwayFromZero);
        if (total > 9999999999.99m)
            return BadRequest("Valor total excede o limite permitido.");
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeVendida = x.Quantidade;
        e.DataVenda = x.Data.Date;
        e.ValorTotal = total;
        e.ValorUnitario = preco;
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
