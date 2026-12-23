using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class UsuarioToken
{
    public long Idtoken { get; set; }

    public int Idusuario { get; set; }

    public string Tipo { get; set; } = null!;

    public string TokenHash { get; set; } = null!;

    public DateTime DataCriacao { get; set; }

    public DateTime DataExpiracao { get; set; }

    public DateTime? UsadoEm { get; set; }

    public virtual Usuario IdusuarioNavigation { get; set; } = null!;
}
