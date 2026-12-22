using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class UsuarioOrganizacao
{
    public int Idusuario { get; set; }

    public int Idorganizacao { get; set; }

    public string TipoOrg { get; set; } = null!;

    public string Perfil { get; set; } = null!;

    public bool? Ativo { get; set; }

    public DateTime DataVinculo { get; set; }

    public virtual ICollection<Doacao> Doacaos { get; set; } = new List<Doacao>();

    public virtual Usuario IdusuarioNavigation { get; set; } = null!;

    public virtual Organizacao Organizacao { get; set; } = null!;

    public virtual ICollection<Producao> Producaos { get; set; } = new List<Producao>();

    public virtual ICollection<Sobra> SobraUsuarioOrganizacaoNavigations { get; set; } =
        new List<Sobra>();

    public virtual ICollection<Sobra> SobraUsuarioOrganizacaos { get; set; } = new List<Sobra>();

    public virtual ICollection<Vendum> Venda { get; set; } = new List<Vendum>();
}
