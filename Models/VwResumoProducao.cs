using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class VwResumoProducao
{
    public int Idproducao { get; set; }

    public int Idestabelecimento { get; set; }

    public int Idcategoria { get; set; }

    public string Categoria { get; set; } = null!;

    public int Idalimento { get; set; }

    public string TipoItem { get; set; } = null!;

    public string Alimento { get; set; } = null!;

    public DateTime DataProducao { get; set; }

    public decimal QuantidadeProduzida { get; set; }

    public decimal QuantidadeVendida { get; set; }

    public decimal QuantidadeSobra { get; set; }

    public decimal QuantidadeDoada { get; set; }

    public decimal QuantidadeDescartada { get; set; }

    public decimal CustoDesperdicio { get; set; }

    public decimal CustoReaproveitado { get; set; }
}
