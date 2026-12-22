using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using reaproveita_.Enums;
using reaproveita_.Interfaces;

namespace reaproveita_.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GerarToken(
            string idUsuario,
            string email,
            PerfilUsuario? perfil,
            int? org = null
        )
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, idUsuario),
                new Claim(ClaimTypes.Email, email),
                new Claim("Perfil", perfil?.ToString() ?? "SemContexto"),
            };
            if (org.HasValue)
                claims.Add(new Claim("OrganizacaoId", org.Value.ToString()));
            var chave = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key não configurada.");

            var chaveBytes = Convert.FromBase64String(chave);
            var securityKey = new SymmetricSecurityKey(chaveBytes);

            var credenciais = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer não configurado.");

            var audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT Audience não configurado.");

            var agora = DateTime.UtcNow;

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: agora,
                expires: agora.AddHours(1),
                signingCredentials: credenciais
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
