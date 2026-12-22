using System.Collections.Generic;
using reaproveita_.Enums;

namespace reaproveita_.Security
{
    public static class PermissoesPorPerfil
    {
        public static readonly Dictionary<PerfilUsuario, List<string>> Permissoes = new Dictionary<
            PerfilUsuario,
            List<string>
        >
        {
            //ADMINGERAL
            {
                PerfilUsuario.AdminGeral,
                new List<string>
                {
                    Organizacoes.Visualizar,
                    Organizacoes.Cadastrar,
                    Organizacoes.Editar,
                    Organizacoes.Desativar,
                    Producao.Visualizar,
                    Producao.Registrar,
                    Producao.Editar,
                    Vendas.Visualizar,
                    Vendas.Registrar,
                    Vendas.Editar,
                    Desperdicios.Visualizar,
                    Desperdicios.Registrar,
                    Desperdicios.Editar,
                    Relatorios.Visualizar,
                    Relatorios.Exportar,
                    Usuarios.Visualizar,
                    Usuarios.Registrar,
                    Usuarios.Editar,
                    Usuarios.GerenciarAcessos,
                    Doacoes.Visualizar,
                    Doacoes.Registrar,
                    Doacoes.Editar,
                    Doacoes.AtualizarStatus,
                }
            },
            // GESTOR
            {
                PerfilUsuario.Gestor,
                new List<string>
                {
                    Organizacoes.Visualizar,
                    Organizacoes.Editar,
                    Producao.Visualizar,
                    Producao.Registrar,
                    Producao.Editar,
                    Vendas.Visualizar,
                    Vendas.Registrar,
                    Vendas.Editar,
                    Desperdicios.Visualizar,
                    Desperdicios.Registrar,
                    Desperdicios.Editar,
                    Relatorios.Visualizar,
                    Relatorios.Exportar,
                    Usuarios.Visualizar,
                    Usuarios.Registrar,
                    Usuarios.Editar,
                    Doacoes.Visualizar,
                    Doacoes.Registrar,
                    Doacoes.Editar,
                    Doacoes.AtualizarStatus,
                }
            },
            // FUNCIONÁRIO
            {
                PerfilUsuario.Funcionario,
                new List<string>
                {
                    Producao.Visualizar,
                    Producao.Registrar,
                    Vendas.Visualizar,
                    Vendas.Registrar,
                    Desperdicios.Visualizar,
                    Desperdicios.Registrar,
                }
            },
            // REPRESENTANTE
            {
                PerfilUsuario.Representante,
                new List<string> { Doacoes.Visualizar, Doacoes.AtualizarStatus }
            },
        };

        public static bool PossuiPermissao(PerfilUsuario perfil, string permissao)
        {
            if (Permissoes.TryGetValue(perfil, out var permissoes))
            {
                return permissoes.Contains(permissao);
            }

            return false;
        }
    }
}
