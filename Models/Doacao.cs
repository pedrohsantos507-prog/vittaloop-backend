using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Doacao
{
    public int Iddoacao { get; set; }

    public int Idestabelecimento { get; set; }

    public string TipoOrgEstab { get; set; } = null!;

    public int? Idinstituicao { get; set; }

    public string TipoOrgInst { get; set; } = null!;

    public int IdusuarioResponsavel { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime PrazoRetirada { get; set; }

    public DateTime? DataAceite { get; set; }

    public DateTime? DataConclusao { get; set; }

    public string Status { get; set; } = null!;

    public string? Observacao { get; set; }

    public virtual Organizacao Organizacao { get; set; } = null!;

    public virtual Organizacao? OrganizacaoNavigation { get; set; }

    public virtual ICollection<Sobra> Sobras { get; set; } = new List<Sobra>();

    public virtual UsuarioOrganizacao UsuarioOrganizacao { get; set; } = null!;
}
