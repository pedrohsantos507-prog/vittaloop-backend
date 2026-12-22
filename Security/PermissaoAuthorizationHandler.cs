using Microsoft.AspNetCore.Authorization;
using reaproveita_.Enums;

namespace reaproveita_.Security
{
    public class PermissaoAuthorizationHandler : AuthorizationHandler<PermissaoRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissaoRequirement requirement
        )
        {
            var perfilClaim = context.User.FindFirst("Perfil");

            if (perfilClaim == null)
            {
                return Task.CompletedTask;
            }
            if (!Enum.TryParse<PerfilUsuario>(perfilClaim.Value, out var perfil))
            {
                return Task.CompletedTask;
            }
            if (!Enum.IsDefined(typeof(PerfilUsuario), perfil))
            {
                return Task.CompletedTask;
            }
            if (PermissoesPorPerfil.PossuiPermissao(perfil, requirement.Permissao))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
