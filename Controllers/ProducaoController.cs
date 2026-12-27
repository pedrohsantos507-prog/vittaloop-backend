using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/producao")]
public class ProducaoController(AppDbContext db) : OperacionalBase(db)
{
    public record Entrada(int AlimentoId, decimal Quantidade, DateTime Data);

    private IQueryable<Producao> Consulta() =>
        Db.Producaos.Where(e => e.Idestabelecimento == Org);

    private static object Saida(Producao e) =>
        new
        {
            id = e.Idproducao,
            alimentoId = e.Idalimento,
            quantidade = e.QuantidadeProduzida,
            data = e.DataProducao.ToString("yyyy-MM-dd"),
        };

    [HttpGet, Authorize(Policy = "Producao.Visualizar")]
    public async Task<IActionResult> Listar()
    {
        var lotes = await Consulta().AsNoTracking().OrderByDescending(p => p.DataProducao)
            .ThenByDescending(p => p.Idproducao)
            .Select(p => new
            {
                id = p.Idproducao,
                alimentoId = p.Idalimento,
                nomeAlimento = p.Alimento.Nome,
                unidadeMedida = p.Alimento.UnidadeMedida,
                precoUnitario = p.Alimento.PrecoVenda,
                alimentoAtivo = p.Alimento.Ativo == true,
                quantidade = p.QuantidadeProduzida,
                vendido = p.Venda.Sum(v => (decimal?)v.QuantidadeVendida) ?? 0,
                reservado = p.Sobras.Sum(s => (decimal?)s.QuantidadeSobra) ?? 0,
                saldo = p.QuantidadeProduzida
                    - (p.Venda.Sum(v => (decimal?)v.QuantidadeVendida) ?? 0)
                    - (p.Sobras.Sum(s => (decimal?)s.QuantidadeSobra) ?? 0),
                data = p.DataProducao
            }).ToListAsync();
        return Ok(lotes.Select(p => new
            {
                p.id, p.alimentoId, p.nomeAlimento, p.unidadeMedida, p.precoUnitario, p.alimentoAtivo,
                p.quantidade, p.vendido, p.reservado, p.saldo,
                data = p.data.ToString("yyyy-MM-dd")
            }));
    }

    [HttpPost, Authorize(Policy = "Producao.Registrar")]
    public async Task<IActionResult> Criar(Entrada x)
    {
        if (x.Quantidade <= 0 || x.Quantidade > 999999999.999m || decimal.Round(x.Quantidade, 3) != x.Quantidade || x.Data == default || !await AlimentoValido(x.AlimentoId))
            return BadRequest("Informe um alimento ativo, quantidade positiva e data válida.");
        var e = new Producao { Idestabelecimento = Org, Idusuario = UsuarioId };
        e.Idalimento = x.AlimentoId;
        e.QuantidadeProduzida = x.Quantidade;
        e.DataProducao = x.Data.Date;
        Db.Add(e);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpPut("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Atualizar(int id, Entrada x)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idproducao == id);
        if (e == null)
            return NotFound();
        if (x.Quantidade <= 0 || x.Quantidade > 999999999.999m || decimal.Round(x.Quantidade, 3) != x.Quantidade || x.Data == default || !await AlimentoValido(x.AlimentoId))
            return BadRequest("Informe um alimento ativo, quantidade positiva e data válida.");
        e.Idalimento = x.AlimentoId;
        e.QuantidadeProduzida = x.Quantidade;
        e.DataProducao = x.Data.Date;
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        return Ok(Saida(e));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "Producao.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idproducao == id);
        if (e == null)
            return NotFound();
        Db.Remove(e);
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
