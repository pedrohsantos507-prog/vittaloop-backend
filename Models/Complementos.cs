namespace reaproveita_.Models;

public partial class Organizacao
{
    public string? HorarioAbertura { get; set; }
    public string? HorarioFechamento { get; set; }
}

public partial class UsuarioOrganizacao
{
    public string? Cargo { get; set; }
}

public class Convite
{
    public int Id { get; set; }
    public int OrganizacaoId { get; set; }
    public string Email { get; set; } = null!;
    public string Cargo { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime DataEnvio { get; set; }
}
