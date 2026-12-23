using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Sobra
{
    public int Idsobra { get; set; }

    public int Idestabelecimento { get; set; }

    public int Idalimento { get; set; }

    public int? Idproducao { get; set; }

    public int Idusuario { get; set; }

    public decimal QuantidadeSobra { get; set; }

    public DateTime DataRegistro { get; set; }

    public string? Destino { get; set; }

    public string? Observacao { get; set; }

    public string CondicaoAlimento { get; set; } = null!;

    public decimal? Temperatura { get; set; }

    public string? CondicaoArmazenamento { get; set; }

    public bool? EmbalagemAdequada { get; set; }

    public DateTime? PrazoConsumo { get; set; }

    public int? IdusuarioAvaliador { get; set; }

    public DateTime? DataAvaliacao { get; set; }

    public int? Iddoacao { get; set; }

    public decimal QuantidadeDoada { get; set; }

    public decimal QuantidadeDescartada { get; set; }

    public string? MotivoDescarte { get; set; }

    public DateTime? DataDescarte { get; set; }

    public virtual Alimento Alimento { get; set; } = null!;

    public virtual Doacao? Doacao { get; set; }

    public virtual Producao? Producao { get; set; }

    public virtual UsuarioOrganizacao UsuarioOrganizacao { get; set; } = null!;

    public virtual UsuarioOrganizacao? UsuarioOrganizacaoNavigation { get; set; }
}
