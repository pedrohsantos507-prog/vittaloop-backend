using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Data;
using reaproveita_.Models;
using System.ComponentModel.DataAnnotations;

namespace reaproveita_.Controllers;

[ApiController, Route("api/conta")]
public class ContaController(
    AppDbContext db,
    IConfiguration config,
    IWebHostEnvironment env,
    ILogger<ContaController> log
) : ControllerBase
{
    public record Pedido(string Email);

    public record Confirmacao(string Token, string? Senha);

    static string Hash(string t) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(t)));

    [HttpPost("recuperar")]
    public Task<IActionResult> Recuperar(Pedido x) => Emitir(x.Email, "RECUPERACAO_SENHA");

    [HttpPost("confirmacao")]
    public Task<IActionResult> ConfirmacaoEmail(Pedido x) => Emitir(x.Email, "CONFIRMACAO_EMAIL");

    async Task<IActionResult> Emitir(string email, string tipo)
    {
        var u = await db.Usuarios.SingleOrDefaultAsync(u =>
            u.Email == email.Trim().ToLowerInvariant() && u.Ativo == true
        );

        if (
            string.IsNullOrWhiteSpace(email)
            || !new EmailAddressAttribute().IsValid(email.Trim())
        )
        {
            return BadRequest("E-mail inválido.");
        }

        if (u == null)
            return Ok();

        if (tipo == "CONFIRMACAO_EMAIL" && u.EmailVerificado)
               return Ok();

        var t = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var agora = DateTime.UtcNow;
        db.Add(
            new UsuarioToken
            {
                Idusuario = u.Idusuario,
                Tipo = tipo,
                TokenHash = Hash(t),
                DataCriacao = agora,
                DataExpiracao = agora.AddMinutes(30),
            }
        );
        await db.SaveChangesAsync();
        var host = config["Smtp:Host"];
        if (!string.IsNullOrWhiteSpace(host))
        {
            try
            {
                using var smtp = new SmtpClient(host, int.Parse(config["Smtp:Port"] ?? "587"))
                {
                    EnableSsl = true,
                    Credentials = new System.Net.NetworkCredential(
                        config["Smtp:User"],
                        config["Smtp:Password"]
                    ),
                };
                using var msg = new MailMessage(
                    config["Smtp:From"]!,
                    u.Email,
                    "Reaproveita+ — código",
                    t
                );
                await smtp.SendMailAsync(msg);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Falha SMTP");
            }
        }
        else if (env.IsDevelopment())
            log.LogInformation("Código local de teste para {Email}: {Token}", u.Email, t);
        return Ok();
    }

    [HttpPost("redefinir")]
    public Task<IActionResult> Redefinir(Confirmacao x) => Consumir(x, "RECUPERACAO_SENHA");

    [HttpPost("confirmar")]
    public Task<IActionResult> Confirmar(Confirmacao x) => Consumir(x, "CONFIRMACAO_EMAIL");


    async Task<IActionResult> Consumir(Confirmacao x, string tipo)
    {
        if (string.IsNullOrWhiteSpace(x.Token))
            return BadRequest("Código inválido.");

        if (tipo == "RECUPERACAO_SENHA" && (x.Senha == null || x.Senha.Length < 8))
            return BadRequest();
        await using var tx = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable
        );
        var hash = Hash(x.Token.Trim());
        var t = await db
            .UsuarioTokens.Include(t => t.IdusuarioNavigation)
            .SingleOrDefaultAsync(t =>
                t.TokenHash == hash
                && t.Tipo == tipo
                && t.UsadoEm == null
                && t.DataExpiracao > DateTime.UtcNow
            );
        if (t == null || t.IdusuarioNavigation.Ativo != true)
            return BadRequest("Código inválido ou expirado");
        var u = t.IdusuarioNavigation;
        if (tipo == "CONFIRMACAO_EMAIL")
            u.EmailVerificado = true;
        else
            u.SenhaHash = new PasswordHasher<Usuario>().HashPassword(u, x.Senha!);
        t.UsadoEm = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok();
    }
}
