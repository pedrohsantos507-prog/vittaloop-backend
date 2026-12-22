using reaproveita_.Enums;

namespace reaproveita_.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(string idUsuario, string email, PerfilUsuario? perfil, int? org = null);
    }
}
