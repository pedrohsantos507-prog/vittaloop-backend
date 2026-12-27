
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using reaproveita_.Data;

namespace reaproveita_.Controllers;

[ApiController, Authorize]
public abstract class OperacionalBase(AppDbContext db)
    : ControllerBase, IAsyncActionFilter
{
    protected AppDbContext Db => db;

    protected int Org { get; private set; }

    protected int UsuarioId { get; private set; }

    protected string Perfil { get; private set; } = string.Empty;

    [NonAction]
    public async Task OnActionExecutionAsync(
        ActionExecutingContext c,
        ActionExecutionDelegate next
    )
    {
        // Identifica o usuário e a organização pelo JWT
        if (
            !int.TryParse(
                User.FindFirstValue("OrganizacaoId"),
                out var org
            )
            || !int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id
            )
            || org <= 0
            || id <= 0
        )
        {
            c.Result = new ForbidResult();
            return;
        }

        // Identifica o perfil presente no token
        var perfil = User.FindFirstValue("Perfil")
            ?.ToUpperInvariant();

        if (
            perfil != "GESTOR"
            && perfil != "FUNCIONARIO"
            && perfil != "REPRESENTANTE"
        )
        {
            c.Result = new ForbidResult();
            return;
        }

        // Instituições podem acessar o controller de doações
        var permiteInstituicao = this is DoacoesController;

        // Valida o vínculo, o perfil e a organização
        var vinculoValido = await db.UsuarioOrganizacaos
            .AnyAsync(v =>
                v.Idusuario == id
                && v.Idorganizacao == org
                && v.Ativo == true
                && v.IdusuarioNavigation.Ativo == true
                && v.Organizacao.Status == "APROVADA"
                && v.Perfil == perfil
                && (
                    (
                        v.TipoOrg == "ESTABELECIMENTO"
                        && (
                            perfil == "GESTOR"
                            || perfil == "FUNCIONARIO"
                        )
                    )
                    || (
                        permiteInstituicao
                        && v.TipoOrg == "INSTITUICAO"
                        && perfil == "REPRESENTANTE"
                    )
                )
            );

        if (!vinculoValido)
        {
            c.Result = new ForbidResult();
            return;
        }

        // Disponibiliza os dados para os controllers
        Org = org;
        UsuarioId = id;
        Perfil = perfil;

        // Executa a ação solicitada
        var result = await next();

        // Trata conflitos de atualização no banco
        if (result.Exception is DbUpdateException || result.Exception is MySqlException)
        {
            result.ExceptionHandled = true;

            var log = HttpContext.RequestServices.GetRequiredService<ILogger<OperacionalBase>>();
            log.LogWarning(result.Exception, "Falha ao gravar operação da organização {Org}", Org);
            var mysql = result.Exception.GetBaseException() as MySqlException;
            var mensagem = mysql?.Number switch
            {
                1062 => "Já existe um registro com esses dados.",
                1451 => "Este registro possui vínculos e não pode ser excluído ou alterado.",
                1452 => "O alimento, lote ou vínculo informado não existe ou não pertence à organização.",
                3819 => "Os dados não atendem às regras do banco de dados.",
                1644 => "A operação viola uma regra do banco. Confira o saldo do lote e os dados informados.",
                1205 or 1213 => "Outra operação está atualizando estes dados. Atualize a página e tente novamente.",
                _ => "Não foi possível gravar os dados. Consulte o log da API."
            };
            result.Result = new ConflictObjectResult(new { mensagem });
        }
    }

    // Verifica se o usuário é gestor
    protected bool Gestor =>
        Perfil == "GESTOR";

    // Verifica se o usuário é funcionário
    protected bool Funcionario =>
        Perfil == "FUNCIONARIO";

    // Verifica se o usuário é representante
    protected bool Representante =>
        Perfil == "REPRESENTANTE";

    // Valida o lote e o saldo dentro da transação que grava a operação.
    // Uma sobra já inclui doações e descartes; não se deve descontá-los duas vezes.
    protected async Task<IActionResult?> ValidarLote(
        int producaoId, int alimentoId, decimal quantidade, DateTime data,
        int? vendaEditada = null, int? sobraEditada = null)
    {
        if (quantidade <= 0 || quantidade > 999999999.999m ||
            decimal.Round(quantidade, 3) != quantidade || data == default ||
            data.Date == DateTime.MaxValue.Date || !await AlimentoValido(alimentoId))
            return BadRequest("Informe um alimento ativo, uma data e uma quantidade válida (até três casas decimais).");

        var lote = await db.Producaos.AsNoTracking().SingleOrDefaultAsync(p =>
            p.Idproducao == producaoId && p.Idalimento == alimentoId && p.Idestabelecimento == Org);
        if (lote == null)
            return BadRequest("Selecione um lote de produção do alimento neste estabelecimento.");
        if (data.Date < lote.DataProducao.Date)
            return BadRequest("A data do registro não pode ser anterior à produção.");

        var vendasConsulta = db.Venda.Where(v => v.Idproducao == producaoId && v.Idestabelecimento == Org);
        if (vendaEditada is int vendaId)
            vendasConsulta = vendasConsulta.Where(v => v.Idvenda != vendaId);
        var sobrasConsulta = db.Sobras.Where(s => s.Idproducao == producaoId && s.Idestabelecimento == Org);
        if (sobraEditada is int sobraId)
            sobrasConsulta = sobrasConsulta.Where(s => s.Idsobra != sobraId);
        var vendas = await vendasConsulta.SumAsync(v => (decimal?)v.QuantidadeVendida) ?? 0;
        var sobras = await sobrasConsulta.SumAsync(s => (decimal?)s.QuantidadeSobra) ?? 0;
        var saldo = lote.QuantidadeProduzida - vendas - sobras;
        if (quantidade > saldo)
            return Conflict(new { mensagem = $"Saldo insuficiente neste lote. Disponível: {Math.Max(0, saldo):0.###}." });

        return null;
    }

    // Valida se o alimento pertence ao estabelecimento
    protected Task<bool> AlimentoValido(int id) =>
        db.Alimentos.AnyAsync(a =>
            a.Idalimento == id
            && a.Idestabelecimento == Org
            && a.Ativo == true
        );
}
