using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Categorium
{
    public int Idcategoria { get; set; }

    public int Idestabelecimento { get; set; }

    public string TipoOrg { get; set; } = null!;

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public bool? Ativo { get; set; }

    public virtual ICollection<Alimento> Alimentos { get; set; } = new List<Alimento>();

    public virtual Organizacao Organizacao { get; set; } = null!;
}
