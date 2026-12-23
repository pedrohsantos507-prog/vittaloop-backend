using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Producao
{
    public int Idproducao { get; set; }

    public int Idestabelecimento { get; set; }

    public int Idalimento { get; set; }

    public int Idusuario { get; set; }

    public decimal QuantidadeProduzida { get; set; }

    public decimal CustoUnitario { get; set; }

    public DateTime DataProducao { get; set; }

    public string? Observacao { get; set; }

    public virtual Alimento Alimento { get; set; } = null!;

    public virtual ICollection<Sobra> Sobras { get; set; } = new List<Sobra>();

    public virtual UsuarioOrganizacao UsuarioOrganizacao { get; set; } = null!;

    public virtual ICollection<Vendum> Venda { get; set; } = new List<Vendum>();
}
