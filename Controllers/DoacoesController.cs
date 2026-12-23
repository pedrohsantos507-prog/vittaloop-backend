using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[Route("api/doacoes")]
public class DoacoesController(AppDbContext db) : OperacionalBase(db)
{
    bool Instituicao => User.FindFirst("Perfil")?.Value == "Representante";

    [HttpGet, Authorize(Policy = "Doacoes.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok(
            await Db
                .Doacaos.Where(d =>
                    Instituicao
                        ? (
                            d.Idinstituicao == Org
                            || (d.Status == "DISPONIVEL" && d.PrazoRetirada > DateTime.UtcNow)
                        )
                        : d.Idestabelecimento == Org
                )
                .Select(d => new
                {
                    id = d.Iddoacao,
                    d.Status,
                    d.PrazoRetirada,
                    d.Observacao,
                    d.Idestabelecimento,
                    d.Idinstituicao,
                    itens = d.Sobras.Select(s => new
                    {
                        s.Idsobra,
                        s.QuantidadeDoada,
                        nome = s.Alimento.Nome,
                    }),
                })
                .ToListAsync()
        );

    public record Oferta(
        int SobraId,
        DateTime PrazoRetirada,
        DateTime PrazoConsumo,
        string Armazenamento,
        bool EmbalagemAdequada,
        string? Observacao
    );

    [HttpPost, Authorize(Policy = "Doacoes.Registrar")]
    public async Task<IActionResult> Criar(Oferta x)
    {
        var agora = DateTime.UtcNow;
        if (
            Instituicao
            || !x.EmbalagemAdequada
            || string.IsNullOrWhiteSpace(x.Armazenamento)
            || x.PrazoRetirada <= agora
            || x.PrazoConsumo < x.PrazoRetirada
        )
            return BadRequest();
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var s = await Db.Sobras.SingleOrDefaultAsync(s =>
            s.Idsobra == x.SobraId
            && s.Idestabelecimento == Org
            && s.Iddoacao == null
            && s.QuantidadeDescartada == 0
        );
        if (s == null)
            return NotFound();
        var d = new Doacao
        {
            Idestabelecimento = Org,
            IdusuarioResponsavel = UsuarioId,
            TipoOrgEstab = "ESTABELECIMENTO",
            TipoOrgInst = "INSTITUICAO",
            DataCriacao = agora,
            PrazoRetirada = x.PrazoRetirada,
            Status = "DISPONIVEL",
            Observacao = x.Observacao,
        };
        Db.Add(d);
        await Db.SaveChangesAsync();
        s.Iddoacao = d.Iddoacao;
        s.QuantidadeDoada = s.QuantidadeSobra;
        s.CondicaoAlimento = "APTO";
        s.IdusuarioAvaliador = UsuarioId;
        s.DataAvaliacao = agora;
        s.CondicaoArmazenamento = x.Armazenamento;
        s.EmbalagemAdequada = true;
        s.PrazoConsumo = x.PrazoConsumo;
        await Db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { id = d.Iddoacao });
    }

    public record Mudanca(string Status);

    [HttpPut("{id:int}/status"), Authorize(Policy = "Doacoes.AtualizarStatus")]
    public async Task<IActionResult> Alterar(int id, Mudanca x)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var d = await Db.Doacaos.FindAsync(id);
        if (d == null)
            return NotFound();
        if (
            Instituicao
            && d.Status == "DISPONIVEL"
            && x.Status == "ACEITA"
            && d.PrazoRetirada > DateTime.UtcNow
        )
        {
            d.Idinstituicao = Org;
            d.DataAceite = DateTime.UtcNow;
        }
        else if (
            !Instituicao
            && d.Idestabelecimento == Org
            && d.Status == "ACEITA"
            && x.Status == "RETIRADA"
            && d.PrazoRetirada > DateTime.UtcNow
        ) { }
        else if (
            Instituicao
            && d.Idinstituicao == Org
            && d.Status == "RETIRADA"
            && x.Status == "CONCLUIDA"
        )
        {
            d.DataConclusao = DateTime.UtcNow;
        }
        else if (
            !Instituicao
            && d.Idestabelecimento == Org
            && (d.Status == "DISPONIVEL" || d.Status == "ACEITA")
            && x.Status == "CANCELADA"
        ) { }
        else
            return Forbid();
        d.Status = x.Status;
        await Db.SaveChangesAsync();
        await tx.CommitAsync();
        return NoContent();
    }
}
