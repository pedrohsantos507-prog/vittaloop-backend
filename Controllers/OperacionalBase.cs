
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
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
        if (result.Exception is DbUpdateException)
        {
            result.ExceptionHandled = true;

            result.Result = new ConflictObjectResult(
                "Dados incompatíveis."
            );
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

    // Valida se o alimento pertence ao estabelecimento
    protected Task<bool> AlimentoValido(int id) =>
        db.Alimentos.AnyAsync(a =>
            a.Idalimento == id
            && a.Idestabelecimento == Org
            && a.Ativo == true
        );
}
