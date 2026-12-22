using Microsoft.EntityFrameworkCore;
using reaproveita_.Models;

namespace reaproveita_.Data;

public partial class AppDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Organizacao>()
            .Property(x => x.HorarioAbertura)
            .HasColumnName("horario_abertura");

        modelBuilder
            .Entity<Organizacao>()
            .Property(x => x.HorarioFechamento)
            .HasColumnName("horario_fechamento");

        modelBuilder.Entity<UsuarioOrganizacao>().Property(x => x.Cargo).HasColumnName("cargo");

        modelBuilder.Entity<Convite>(e =>
        {
            e.ToTable("convite");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OrganizacaoId).HasColumnName("organizacao_id");
            e.Property(x => x.Email).HasColumnName("email");
            e.Property(x => x.Cargo).HasColumnName("cargo");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.DataEnvio).HasColumnName("data_envio");
        });
    }
}
