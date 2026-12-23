using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class VwEconomiaMensal
{
    public int Idestabelecimento { get; set; }

    public string? Mes { get; set; }

    public decimal? TotalProduzido { get; set; }

    public decimal? TotalDescartado { get; set; }

    public decimal? CustoDesperdicio { get; set; }

    public decimal? CustoReaproveitado { get; set; }
}
