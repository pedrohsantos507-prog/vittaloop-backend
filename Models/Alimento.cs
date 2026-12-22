using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Alimento
{
    public int Idalimento { get; set; }

    public int Idestabelecimento { get; set; }

    public string TipoOrg { get; set; } = null!;

    public int Idcategoria { get; set; }

    public string TipoItem { get; set; } = null!;

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string UnidadeMedida { get; set; } = null!;

    public decimal CustoUnitario { get; set; }

    public decimal PrecoVenda { get; set; }

    public DateTime DataCadastro { get; set; }

    public bool? Ativo { get; set; }

    public virtual Categorium Categorium { get; set; } = null!;

    public virtual Organizacao Organizacao { get; set; } = null!;

    public virtual ICollection<Producao> Producaos { get; set; } = new List<Producao>();

    public virtual ICollection<Sobra> Sobras { get; set; } = new List<Sobra>();

    public virtual ICollection<Vendum> Venda { get; set; } = new List<Vendum>();
}
