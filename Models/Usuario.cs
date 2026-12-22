using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Usuario
{
    public int Idusuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string? Telefone { get; set; }

    public bool IsAdminGeral { get; set; }

    public bool AceitouTermos { get; set; }

    public DateTime? DataAceiteTermos { get; set; }

    public bool EmailVerificado { get; set; }

    public DateTime DataCadastro { get; set; }

    public DateTime? UltimoAcesso { get; set; }

    public bool? Ativo { get; set; }

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual ICollection<UsuarioOrganizacao> UsuarioOrganizacaos { get; set; } =
        new List<UsuarioOrganizacao>();

    public virtual ICollection<UsuarioToken> UsuarioTokens { get; set; } = new List<UsuarioToken>();
}
