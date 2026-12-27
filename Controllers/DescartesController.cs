using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/descartes")]
public class DescartesController(AppDbContext db) : OperacionalBase(db)
{
    public record Entrada(
        int ProducaoId,
        int AlimentoId,
        decimal Quantidade,
        DateTime Data,
        string Motivo
    );

    private IQueryable<Sobra> Consulta() =>
        Db.Sobras.Where(e =>
            e.Idestabelecimento == Org
            && (e.Destino == "DESCARTE" && e.QuantidadeDescartada > 0 && e.Iddoacao == null)
        );


    private static object Saida(Sobra e) =>
        new
        {
            id = e.Idsobra,
            alimentoId = e.Idalimento,
            producaoId = e.Idproducao,
            quantidade = e.QuantidadeDescartada,
            data = e.DataRegistro.ToString("yyyy-MM-dd"),
            motivo = e.MotivoDescarte,
        };


    [HttpGet, Authorize(Policy = "Desperdicios.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Consulta().AsNoTracking().ToListAsync()).Select(Saida));

    [HttpPost, Authorize(Policy = "Desperdicios.Registrar")]
    public async Task<IActionResult> Criar(Entrada x)
    {
        if (string.IsNullOrWhiteSpace(x.Motivo) || x.Motivo.Trim().Length > 150)
            return BadRequest("Informe o motivo do descarte (até 150 caracteres).");
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var erro = await ValidarLote(x.ProducaoId, x.AlimentoId, x.Quantidade, x.Data);
        if (erro != null)
            return erro;
        var e = new Sobra
        {
            Idestabelecimento = Org,
            Idusuario = UsuarioId,
            CondicaoAlimento = "AGUARDANDO_AVALIACAO",
        };
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeSobra = x.Quantidade;
        e.DataRegistro = x.Data.Date;
        e.QuantidadeDescartada = x.Quantidade;
        e.MotivoDescarte = x.Motivo.Trim();
        e.DataDescarte = x.Data.Date;
        e.Destino = "DESCARTE";
        Db.Add(e);
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        await tx.CommitAsync();
        return Ok(Saida(e));
    }

    [HttpPut("{id:int}"), Authorize(Policy = "Desperdicios.Editar")]
    public async Task<IActionResult> Atualizar(int id, Entrada x)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idsobra == id);
        if (e == null)
            return NotFound();
        if (string.IsNullOrWhiteSpace(x.Motivo) || x.Motivo.Trim().Length > 150)
            return BadRequest("Informe o motivo do descarte (até 150 caracteres).");
        var erro = await ValidarLote(x.ProducaoId, x.AlimentoId, x.Quantidade, x.Data, sobraEditada: id);
        if (erro != null)
            return erro;
        e.Idproducao = x.ProducaoId;
        e.Idalimento = x.AlimentoId;
        e.QuantidadeSobra = x.Quantidade;
        e.DataRegistro = x.Data.Date;
        e.QuantidadeDescartada = x.Quantidade;
        e.MotivoDescarte = x.Motivo.Trim();
        e.DataDescarte = x.Data.Date;
        e.Destino = "DESCARTE";
        await Db.SaveChangesAsync();
        await Db.Entry(e).ReloadAsync();
        await tx.CommitAsync();
        return Ok(Saida(e));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "Desperdicios.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var e = await Consulta().SingleOrDefaultAsync(e => e.Idsobra == id);
        if (e == null)
            return NotFound();
        Db.Remove(e);
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
