using System;
using System.Collections.Generic;

namespace reaproveita_.Models;

public partial class Organizacao
{
    public int Idorganizacao { get; set; }

    public string Tipo { get; set; } = null!;

    public string? RazaoSocial { get; set; }

    public string NomeFantasia { get; set; } = null!;

    public string Cnpj { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public string? Responsavel { get; set; }

    public string? Descricao { get; set; }

    public string? TipoEstabelecimento { get; set; }

    public string? TipoInstituicao { get; set; }

    public int? CapacidadeAtendimento { get; set; }

    public decimal? CapacidadeRecebimentoKg { get; set; }

    public bool? PossuiRefrigeracao { get; set; }

    public string? HorarioRecebimento { get; set; }

    public string Cep { get; set; } = null!;

    public string Logradouro { get; set; } = null!;

    public string Numero { get; set; } = null!;

    public string? Complemento { get; set; }

    public string Bairro { get; set; } = null!;

    public string Cidade { get; set; } = null!;

    public string Uf { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string Status { get; set; } = null!;

    public string? ObservacaoStatus { get; set; }

    public DateTime DataCadastro { get; set; }

    public virtual ICollection<Alimento> Alimentos { get; set; } = new List<Alimento>();

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual ICollection<Categorium> Categoria { get; set; } = new List<Categorium>();

    public virtual ICollection<Doacao> DoacaoOrganizacaoNavigations { get; set; } =
        new List<Doacao>();

    public virtual ICollection<Doacao> DoacaoOrganizacaos { get; set; } = new List<Doacao>();

    public virtual ICollection<UsuarioOrganizacao> UsuarioOrganizacaos { get; set; } =
        new List<UsuarioOrganizacao>();
}
