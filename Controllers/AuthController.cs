using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Enums;
using reaproveita_.Interfaces;
using reaproveita_.Models;

namespace reaproveita_.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AppDbContext db, ITokenService tokens) : ControllerBase
{
    public record LoginDto(string Email, string Senha);

    public record CadastroDto(
        string Nome,
        string Email,
        string Senha,
        string? Telefone,
        bool Termos
    );

    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastro(CadastroDto x)
    {
        if (
            !x.Termos
            || x.Senha.Length < 8
            || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(x.Email)
        )
            return BadRequest();
        var email = x.Email.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(u => u.Email == email))
            return Conflict();
        var u = new Usuario
        {
            Nome = x.Nome,
            Email = email,
            Telefone = x.Telefone,
            Ativo = true,
            AceitouTermos = true,
            DataAceiteTermos = DateTime.UtcNow,
            DataCadastro = DateTime.UtcNow,
        };
        u.SenhaHash = new PasswordHasher<Usuario>().HashPassword(u, x.Senha);
        db.Add(u);
        await db.SaveChangesAsync();
        return Ok(new { sucesso = true });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto x)
    {
        var email = x.Email.Trim().ToLowerInvariant();
        var u = await db.Usuarios.SingleOrDefaultAsync(u => u.Email == email && u.Ativo == true);
        if (u == null)
            return Unauthorized();
        try
        {
            if (
                new PasswordHasher<Usuario>().VerifyHashedPassword(u, u.SenhaHash, x.Senha)
                == PasswordVerificationResult.Failed
            )
                return Unauthorized();
        }
        catch (FormatException)
        {
            return Unauthorized();
        }
        u.UltimoAcesso = DateTime.UtcNow;
        await db.SaveChangesAsync();
        var vinculos = await db
            .UsuarioOrganizacaos.Where(v => v.Idusuario == u.Idusuario && v.Ativo == true)
            .Select(v => new
            {
                organizacaoId = v.Idorganizacao,
                nomeOrganizacao = v.Organizacao.NomeFantasia,
                tipo = v.TipoOrg,
                perfil = v.Perfil,
                status = v.Organizacao.Status,
            })
            .ToListAsync();
        return Ok(
            new
            {
                id = u.Idusuario,
                u.Nome,
                u.Email,
                u.IsAdminGeral,
                vinculos,
                token = tokens.GerarToken(
                    u.Idusuario.ToString(),
                    u.Email,
                    u.IsAdminGeral ? PerfilUsuario.AdminGeral : null
                ),
            }
        );
    }

    public record ContextoDto(int OrganizacaoId);

    [Authorize, HttpPost("contexto")]
    public async Task<IActionResult> Contexto(ContextoDto x)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return Unauthorized();
        var v = await db
            .UsuarioOrganizacaos.Include(v => v.IdusuarioNavigation)
            .SingleOrDefaultAsync(v =>
                v.Idusuario == id
                && v.Idorganizacao == x.OrganizacaoId
                && v.Ativo == true
                && v.IdusuarioNavigation.Ativo == true
                && v.Organizacao.Status == "APROVADA"
            );
        if (
            v == null
            || !Enum.TryParse<PerfilUsuario>(v.Perfil, true, out var perfil)
            || perfil == PerfilUsuario.AdminGeral
        )
            return Forbid();
        return Ok(
            new
            {
                token = tokens.GerarToken(
                    id.ToString(),
                    v.IdusuarioNavigation.Email,
                    perfil,
                    v.Idorganizacao
                ),
            }
        );
    }
}
