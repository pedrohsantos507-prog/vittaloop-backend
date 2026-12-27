using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;
using System.ComponentModel.DataAnnotations;

namespace reaproveita_.Controllers;

[Route("api")]
public class AdministracaoOperacionalController(AppDbContext db) : OperacionalBase(db)
{
    public record Config(
        string Nome,
        string Telefone,
        string Endereco,
        string HorarioAbertura,
        string HorarioFechamento
    );

    [HttpGet("estabelecimento/configuracoes"), Authorize(Policy = "Organizacoes.Editar")]
    public async Task<IActionResult> Configuracao()
    {
        var o = await Db.Organizacaos.SingleAsync(o => o.Idorganizacao == Org);
        return Ok(
            new Config(
                o.NomeFantasia,
                o.Telefone,
                o.Logradouro,
                o.HorarioAbertura ?? "",
                o.HorarioFechamento ?? ""
            )
        );
    }

    [HttpPut("estabelecimento/configuracoes"), Authorize(Policy = "Organizacoes.Editar")]
    public async Task<IActionResult> Salvar(Config x)
    {
        var o = await Db.Organizacaos.SingleAsync(o => o.Idorganizacao == Org);
        o.NomeFantasia = x.Nome;
        o.Telefone = x.Telefone;
        o.Logradouro = x.Endereco;
        o.HorarioAbertura = x.HorarioAbertura;
        o.HorarioFechamento = x.HorarioFechamento;
        await Db.SaveChangesAsync();
        return Ok(x);
    }

    public record Func(string? Nome, string Email, string Cargo, bool Ativo);

    private IQueryable<UsuarioOrganizacao> Funcionarios() =>
        Db
            .UsuarioOrganizacaos.Include(v => v.IdusuarioNavigation)
            .Where(v => v.Idorganizacao == Org && v.Perfil == "FUNCIONARIO");

    private static object Saida(UsuarioOrganizacao v) =>
        new
        {
            id = v.Idusuario,
            nome = v.IdusuarioNavigation.Nome,
            email = v.IdusuarioNavigation.Email,
            cargo = v.Cargo ?? "Funcionário",
            ativo = v.Ativo == true,
        };

    [HttpGet("funcionarios"), Authorize(Policy = "Usuarios.Visualizar")]
    public async Task<IActionResult> Listar() =>
        Ok((await Funcionarios().ToListAsync()).Select(Saida));

    [HttpPost("funcionarios"), Authorize(Policy = "Usuarios.Registrar")]
    public async Task<IActionResult> Criar(Func x)
    {

        if (
            string.IsNullOrWhiteSpace(x.Email)
            || !new EmailAddressAttribute().IsValid(x.Email.Trim())
            || string.IsNullOrWhiteSpace(x.Cargo)
            || x.Cargo.Trim().Length > 100 || x.Email.Trim().Length > 150
        )
        {
            return BadRequest("E-mail ou cargo inválido.");
        }

        var email = x.Email.Trim().ToLowerInvariant();
        var u = await Db.Usuarios.SingleOrDefaultAsync(u =>
            u.Email == email && u.Ativo == true && u.EmailVerificado
        );
        if (u == null)
            return BadRequest("O funcionário precisa ter uma conta ativa e e-mail confirmado. Use a opção de convite para novos funcionários.");
        if (
            await Db.UsuarioOrganizacaos.AnyAsync(v =>
                v.Idusuario == u.Idusuario && v.Idorganizacao == Org
            )
        )
            return Conflict("Este usuário já possui vínculo com o estabelecimento. Se estiver inativo, reative-o na lista.");
        var v = new UsuarioOrganizacao
        {
            Idusuario = u.Idusuario,
            Idorganizacao = Org,
            TipoOrg = "ESTABELECIMENTO",
            Perfil = "FUNCIONARIO",
            Cargo = x.Cargo.Trim(),
            Ativo = x.Ativo,
            DataVinculo = DateTime.UtcNow,
            IdusuarioNavigation = u,
        };
        Db.Add(v);
        var pendentes = await Db.Set<Convite>().Where(c => c.OrganizacaoId == Org &&
            c.Email == email && c.Status == "PENDENTE").ToListAsync();
        foreach (var convite in pendentes)
            convite.Status = "ACEITO";
        await Db.SaveChangesAsync();
        return Ok(Saida(v));
    }

    [HttpPut("funcionarios/{id:int}"), Authorize(Policy = "Usuarios.Editar")]
    public async Task<IActionResult> Atualizar(int id, Func x)
    {
        var v = await Funcionarios().SingleOrDefaultAsync(v => v.Idusuario == id);
        if (v == null)
            return NotFound();
        if (string.IsNullOrWhiteSpace(x.Cargo) || x.Cargo.Trim().Length > 100)
            return BadRequest("Informe um cargo de até 100 caracteres.");
        v.Cargo = x.Cargo.Trim();
        v.Ativo = x.Ativo;
        await Db.SaveChangesAsync();
        return Ok(Saida(v));
    }

    [HttpDelete("funcionarios/{id:int}"), Authorize(Policy = "Usuarios.Editar")]
    public async Task<IActionResult> Excluir(int id)
    {
        var v = await Funcionarios().SingleOrDefaultAsync(v => v.Idusuario == id);
        if (v == null)
            return NotFound();
        v.Ativo = false;
        await Db.SaveChangesAsync();
        return NoContent();
    }

    public record ConviteDto(string Email, string Cargo);

    [HttpGet("convites"), Authorize(Policy = "Usuarios.Visualizar")]
    public async Task<IActionResult> Convites() =>
        Ok(
            (await Db.Set<Convite>().Where(v => v.OrganizacaoId == Org).ToListAsync()).Select(
                v => new
                {
                    v.Id,
                    v.Email,
                    v.Cargo,
                    v.Status,
                    dataEnvio = v.DataEnvio.ToString("yyyy-MM-dd"),
                }
            )
        );

    [HttpPost("convites"), Authorize(Policy = "Usuarios.Registrar")]
    public async Task<IActionResult> CriarConvite(ConviteDto x)
    {
        if (
            string.IsNullOrWhiteSpace(x.Email)
            || !new EmailAddressAttribute().IsValid(x.Email.Trim())
            || string.IsNullOrWhiteSpace(x.Cargo)
            || x.Cargo.Trim().Length > 100 || x.Email.Trim().Length > 150
        )
        {
            return BadRequest("E-mail ou cargo inválido.");
        }

        var email = x.Email.Trim().ToLowerInvariant();

        if (await Db.Set<Convite>().AnyAsync(v =>
            v.OrganizacaoId == Org
            && v.Email == email
            && v.Status == "PENDENTE"))
        {
            return Conflict("Já existe um convite pendente para este e-mail.");
        }

        if (await Db.UsuarioOrganizacaos.AnyAsync(v =>
            v.Idorganizacao == Org
            && v.IdusuarioNavigation.Email == email))
        {
            return Conflict("Este usuário já possui vínculo com o estabelecimento.");
        }

        var v = new Convite
        {
            OrganizacaoId = Org,
            Email = email,
            Cargo = x.Cargo.Trim(),
            Status = "PENDENTE",
            DataEnvio = DateTime.UtcNow,
        };

        Db.Add(v);
        await Db.SaveChangesAsync();

        return Ok(new
        {
            v.Id,
            v.Email,
            v.Cargo,
            v.Status,
            dataEnvio = v.DataEnvio.ToString("yyyy-MM-dd"),
        });
    }



    [HttpDelete("convites/{id:int}"), Authorize(Policy = "Usuarios.Editar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var v = await Db.Set<Convite>()
            .SingleOrDefaultAsync(v =>
                v.Id == id && v.OrganizacaoId == Org
            );

        if (v == null)
            return NotFound();

        if (v.Status != "PENDENTE")
            return BadRequest("Somente convites pendentes podem ser cancelados.");

        v.Status = "CANCELADO";

        await Db.SaveChangesAsync();

        return NoContent();
    }

}
