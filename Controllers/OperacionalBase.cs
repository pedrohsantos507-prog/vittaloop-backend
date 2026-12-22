using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;

namespace reaproveita_.Controllers;

[ApiController, Authorize]
public abstract class OperacionalBase(AppDbContext db) : ControllerBase, IAsyncActionFilter
{
    protected AppDbContext Db => db;
    protected int Org { get; private set; }
    protected int UsuarioId { get; private set; }

    [NonAction]
    public async Task OnActionExecutionAsync(ActionExecutingContext c, ActionExecutionDelegate next)
    {
        if (
            !int.TryParse(User.FindFirstValue("OrganizacaoId"), out var org)
            || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        )
        {
            c.Result = new ForbidResult();
            return;
        }

        var permiteInstituicao = this is DoacoesController;

        var perfil = User.FindFirstValue("Perfil")?.ToUpperInvariant();
        if (
            !await db.UsuarioOrganizacaos.AnyAsync(v =>
                v.Idusuario == id
                && v.Idorganizacao == org
                && v.Ativo == true
                && v.IdusuarioNavigation.Ativo == true
                && v.Organizacao.Status == "APROVADA"
                && (
                    v.TipoOrg == "ESTABELECIMENTO"
                    || (permiteInstituicao && v.TipoOrg == "INSTITUICAO")
                )
                && v.Perfil == perfil
            )
        )
        {
            c.Result = new ForbidResult();
            return;
        }
        Org = org;
        UsuarioId = id;
        var result = await next();
        if (result.Exception is DbUpdateException)
        {
            result.ExceptionHandled = true;
            result.Result = new ConflictObjectResult("Dados incompatíveis.");
        }
    }

    protected Task<bool> AlimentoValido(int id) =>
        db.Alimentos.AnyAsync(a =>
            a.Idalimento == id && a.Idestabelecimento == Org && a.Ativo == true
        );
}
