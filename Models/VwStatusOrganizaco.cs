using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class VwStatusOrganizaco
{
    public int Idorganizacao { get; set; }

    public string Nome { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? ObservacaoStatus { get; set; }

    public long ItensDoados { get; set; }
}
