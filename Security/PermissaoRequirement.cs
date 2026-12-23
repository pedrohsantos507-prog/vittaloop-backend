using Microsoft.AspNetCore.Authorization;

namespace reaproveita_.Security
{
    public class PermissaoRequirement : IAuthorizationRequirement
    {
        public string Permissao { get; }

        public PermissaoRequirement(string permissao)
        {
            Permissao = permissao;
        }
    }
}
