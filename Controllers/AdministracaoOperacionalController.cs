using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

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

    public record Func(string Nome, string Email, string Cargo, bool Ativo);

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
        var email = x.Email.Trim().ToLowerInvariant();
        var u = await Db.Usuarios.SingleOrDefaultAsync(u =>
            u.Email == email && u.Ativo == true && u.EmailVerificado
        );
        if (u == null)
            return BadRequest("O funcionário deve cadastrar sua conta primeiro.");
        if (
            await Db.UsuarioOrganizacaos.AnyAsync(v =>
                v.Idusuario == u.Idusuario && v.Idorganizacao == Org
            )
        )
            return Conflict();
        var v = new UsuarioOrganizacao
        {
            Idusuario = u.Idusuario,
            Idorganizacao = Org,
            TipoOrg = "ESTABELECIMENTO",
            Perfil = "FUNCIONARIO",
            Cargo = x.Cargo,
            Ativo = x.Ativo,
            DataVinculo = DateTime.UtcNow,
            IdusuarioNavigation = u,
        };
        Db.Add(v);
        await Db.SaveChangesAsync();
        return Ok(Saida(v));
    }

    [HttpPut("funcionarios/{id:int}"), Authorize(Policy = "Usuarios.Editar")]
    public async Task<IActionResult> Atualizar(int id, Func x)
    {
        var v = await Funcionarios().SingleOrDefaultAsync(v => v.Idusuario == id);
        if (v == null)
            return NotFound();
        v.Cargo = x.Cargo;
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
        var v = new Convite
        {
            OrganizacaoId = Org,
            Email = x.Email.Trim().ToLowerInvariant(),
            Cargo = x.Cargo,
            Status = "PENDENTE",
            DataEnvio = DateTime.UtcNow,
        };
        Db.Add(v);
        await Db.SaveChangesAsync();
        return Ok(
            new
            {
                v.Id,
                v.Email,
                v.Cargo,
                v.Status,
                dataEnvio = v.DataEnvio.ToString("yyyy-MM-dd"),
            }
        );
    }

    [HttpDelete("convites/{id:int}"), Authorize(Policy = "Usuarios.Editar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var v = await Db.Set<Convite>()
            .SingleOrDefaultAsync(v => v.Id == id && v.OrganizacaoId == Org);
        if (v == null)
            return NotFound();
        v.Status = "CANCELADO";
        await Db.SaveChangesAsync();
        return NoContent();
    }
}
