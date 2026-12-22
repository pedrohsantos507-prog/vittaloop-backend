using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[ApiController, Authorize, Route("api/organizacoes")]
public class OrganizacoesController(AppDbContext db) : ControllerBase
{
    int Id => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    Task<bool> Admin() =>
        db.Usuarios.AnyAsync(u => u.Idusuario == Id && u.Ativo == true && u.IsAdminGeral);

    public record Entrada(
        string Tipo,
        string Nome,
        string Cnpj,
        string Email,
        string Telefone,
        string Cep,
        string Logradouro,
        string Numero,
        string Bairro,
        string Cidade,
        string Uf,
        string Categoria
    );

    [HttpPost]
    public async Task<IActionResult> Criar(Entrada x)
    {
        if (!await db.Usuarios.AnyAsync(u => u.Idusuario == Id && u.Ativo == true))
            return Forbid();
        if (
            x.Tipo is not ("ESTABELECIMENTO" or "INSTITUICAO")
            || !System.Text.RegularExpressions.Regex.IsMatch(x.Cnpj, @"^\d{14}$")
            || !System.Text.RegularExpressions.Regex.IsMatch(x.Cep, @"^\d{8}$")
            || x.Uf.Length != 2
        )
            return BadRequest("Dados inválidos");
        if (await db.Organizacaos.AnyAsync(o => o.Cnpj == x.Cnpj))
            return Conflict("CNPJ já cadastrado");
        var o = new Organizacao
        {
            Tipo = x.Tipo,
            NomeFantasia = x.Nome,
            Cnpj = x.Cnpj,
            Email = x.Email,
            Telefone = x.Telefone,
            Cep = x.Cep,
            Logradouro = x.Logradouro,
            Numero = x.Numero,
            Bairro = x.Bairro,
            Cidade = x.Cidade,
            Uf = x.Uf,
            Status = "PENDENTE",
            DataCadastro = DateTime.UtcNow,
            TipoEstabelecimento = x.Tipo == "ESTABELECIMENTO" ? x.Categoria : null,
            TipoInstituicao = x.Tipo == "INSTITUICAO" ? x.Categoria : null,
        };
        db.Add(o);
        db.Add(
            new UsuarioOrganizacao
            {
                Idusuario = Id,
                Organizacao = o,
                TipoOrg = x.Tipo,
                Perfil = x.Tipo == "ESTABELECIMENTO" ? "GESTOR" : "REPRESENTANTE",
                Ativo = true,
                DataVinculo = DateTime.UtcNow,
            }
        );
        await db.SaveChangesAsync();
        return Ok(new { id = o.Idorganizacao });
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var admin = await Admin();
        return Ok(
            await db
                .Organizacaos.Where(o =>
                    admin || o.UsuarioOrganizacaos.Any(v => v.Idusuario == Id && v.Ativo == true)
                )
                .Select(o => new
                {
                    id = o.Idorganizacao,
                    nome = o.NomeFantasia,
                    o.Tipo,
                    o.Status,
                    o.Cnpj,
                })
                .ToListAsync()
        );
    }

    public record StatusDto(string Status);

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id, StatusDto x)
    {
        if (!await Admin())
            return Forbid();
        if (x.Status is not ("APROVADA" or "REJEITADA" or "SUSPENSA" or "INATIVA"))
            return BadRequest();
        var o = await db.Organizacaos.FindAsync(id);
        if (o == null)
            return NotFound();
        o.Status = x.Status;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("usuarios/{id:int}/ativo")]
    public async Task<IActionResult> Ativo(int id, AtivoDto x)
    {
        if (!await Admin() || id == Id)
            return Forbid();
        var u = await db.Usuarios.FindAsync(id);
        if (u == null)
            return NotFound();
        u.Ativo = x.Ativo;
        await db.SaveChangesAsync();
        return NoContent();
    }

    public record AtivoDto(bool Ativo);

    [HttpGet("usuarios")]
    public async Task<IActionResult> Usuarios()
    {
        if (!await Admin())
            return Forbid();
        return Ok(
            await db
                .Usuarios.Select(u => new
                {
                    id = u.Idusuario,
                    u.Nome,
                    u.Email,
                    u.Ativo,
                    u.IsAdminGeral,
                })
                .ToListAsync()
        );
    }

    [HttpGet("convites")]
    public async Task<IActionResult> Convites()
    {
        var u = await db.Usuarios.FindAsync(Id);
        if (u == null || u.Ativo != true)
            return Forbid();
        return Ok(
            await db.Set<Convite>()
                .Where(v => v.Email == u.Email && v.Status == "PENDENTE")
                .Select(v => new
                {
                    v.Id,
                    v.OrganizacaoId,
                    v.Cargo,
                })
                .ToListAsync()
        );
    }

    [HttpPost("convites/{id:int}/aceitar")]
    public async Task<IActionResult> Aceitar(int id)
    {
        var u = await db.Usuarios.FindAsync(Id);
        if (u == null || u.Ativo != true || !u.EmailVerificado)
            return Forbid();
        var v = await db.Set<Convite>()
            .SingleOrDefaultAsync(v => v.Id == id && v.Email == u.Email && v.Status == "PENDENTE");
        if (v == null)
            return NotFound();
        if (
            !await db.Organizacaos.AnyAsync(o =>
                o.Idorganizacao == v.OrganizacaoId
                && o.Status == "APROVADA"
                && o.Tipo == "ESTABELECIMENTO"
            )
        )
            return Conflict();
        if (
            await db.UsuarioOrganizacaos.AnyAsync(a =>
                a.Idusuario == Id && a.Idorganizacao == v.OrganizacaoId
            )
        )
            return Conflict();
        db.Add(
            new UsuarioOrganizacao
            {
                Idusuario = Id,
                Idorganizacao = v.OrganizacaoId,
                TipoOrg = "ESTABELECIMENTO",
                Perfil = "FUNCIONARIO",
                Cargo = v.Cargo,
                Ativo = true,
                DataVinculo = DateTime.UtcNow,
            }
        );
        v.Status = "ACEITO";
        await db.SaveChangesAsync();
        return NoContent();
    }
}
