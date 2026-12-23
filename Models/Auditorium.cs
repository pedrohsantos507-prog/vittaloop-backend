using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Auditorium
{
    public long Idauditoria { get; set; }

    public int Idusuario { get; set; }

    public int? Idorganizacao { get; set; }

    public string Acao { get; set; } = null!;

    public string Entidade { get; set; } = null!;

    public string? Idregistro { get; set; }

    public string? ValorAnterior { get; set; }

    public string? ValorNovo { get; set; }

    public DateTime DataAcao { get; set; }

    public virtual Organizacao? IdorganizacaoNavigation { get; set; }

    public virtual Usuario IdusuarioNavigation { get; set; } = null!;
}
