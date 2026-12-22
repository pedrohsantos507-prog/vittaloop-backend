using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Vendum
{
    public int Idvenda { get; set; }

    public int Idestabelecimento { get; set; }

    public int Idalimento { get; set; }

    public int? Idproducao { get; set; }

    public int Idusuario { get; set; }

    public decimal QuantidadeVendida { get; set; }

    public decimal ValorUnitario { get; set; }

    public decimal ValorTotal { get; set; }

    public DateTime DataVenda { get; set; }

    public virtual Alimento Alimento { get; set; } = null!;

    public virtual Producao? Producao { get; set; }

    public virtual UsuarioOrganizacao UsuarioOrganizacao { get; set; } = null!;
}
