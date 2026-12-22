using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace reaproveita_.Security
{
    public class PermissaoPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public PermissaoPolicyProvider(IOptions<AuthorizationOptions> options)
            : base(options) { }

        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            bool permissaoExiste = PermissoesPorPerfil.Permissoes.Values.Any(permissoes =>
                permissoes.Contains(policyName)
            );

            if (!permissaoExiste)
            {
                return base.GetPolicyAsync(policyName);
            }

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissaoRequirement(policyName))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }
    }
}
