using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;

namespace reaproveita_.Controllers;

[Route("api/recomendacoes")]
public class RecomendacoesController(AppDbContext db) : OperacionalBase(db)
{
    [HttpGet, Authorize(Policy = "Relatorios.Visualizar")]
    public async Task<IActionResult> Listar()
    {
        var fim = DateTime.Today;
        var inicio = fim.AddDays(-14);
        var vendas = await Db
            .Venda.Where(v =>
                v.Idestabelecimento == Org && v.DataVenda >= inicio && v.DataVenda < fim
            )
            .GroupBy(v => v.Idalimento)
            .Select(g => new { id = g.Key, total = g.Sum(v => v.QuantidadeVendida) })
            .ToListAsync();
        var alimentos = await Db
            .Alimentos.Where(a => a.Idestabelecimento == Org && a.Ativo == true)
            .ToListAsync();
        return Ok(
            alimentos.Select(a => new
            {
                a.Nome,
                a.UnidadeMedida,
                dias = 14,
                sugestao = decimal.Round(
                    (vendas.FirstOrDefault(v => v.id == a.Idalimento)?.total ?? 0) / 14,
                    3
                ),
                temHistorico = vendas.Any(v => v.id == a.Idalimento),
            })
        );
    }
}
