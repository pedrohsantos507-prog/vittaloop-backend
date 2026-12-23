using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using reaproveita_.Models;

namespace reaproveita_.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public virtual DbSet<Alimento> Alimentos { get; set; }

    public virtual DbSet<Auditorium> Auditoria { get; set; }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Doacao> Doacaos { get; set; }

    public virtual DbSet<Organizacao> Organizacaos { get; set; }

    public virtual DbSet<Producao> Producaos { get; set; }

    public virtual DbSet<Sobra> Sobras { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioOrganizacao> UsuarioOrganizacaos { get; set; }

    public virtual DbSet<UsuarioToken> UsuarioTokens { get; set; }

    public virtual DbSet<Vendum> Venda { get; set; }

    public virtual DbSet<VwEconomiaMensal> VwEconomiaMensals { get; set; }

    public virtual DbSet<VwResumoProducao> VwResumoProducaos { get; set; }

    public virtual DbSet<VwStatusOrganizaco> VwStatusOrganizacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("utf8mb4_unicode_ci").HasCharSet("utf8mb4");

        modelBuilder.Entity<Alimento>(entity =>
        {
            entity.HasKey(e => e.Idalimento).HasName("PRIMARY");

            entity.ToTable("alimento");

            entity
                .HasIndex(e => new { e.Idalimento, e.Idestabelecimento }, "idalimento")
                .IsUnique();

            entity.HasIndex(e => new { e.Idcategoria, e.Idestabelecimento }, "idcategoria");

            entity.HasIndex(e => new { e.Idestabelecimento, e.TipoOrg }, "idestabelecimento");

            entity
                .HasIndex(e => new { e.Idestabelecimento, e.Nome }, "idestabelecimento_2")
                .IsUnique();

            entity.Property(e => e.Idalimento).HasColumnName("idalimento");
            entity
                .Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("ativo");
            entity
                .Property(e => e.CustoUnitario)
                .HasPrecision(12, 4)
                .HasColumnName("custo_unitario");
            entity
                .Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.PrecoVenda).HasPrecision(12, 4).HasColumnName("preco_venda");
            entity
                .Property(e => e.TipoItem)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ALIMENTO'")
                .HasColumnName("tipo_item");
            entity
                .Property(e => e.TipoOrg)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ESTABELECIMENTO'")
                .HasColumnName("tipo_org");
            entity.Property(e => e.UnidadeMedida).HasMaxLength(10).HasColumnName("unidade_medida");

            entity
                .HasOne(d => d.Categorium)
                .WithMany(p => p.Alimentos)
                .HasPrincipalKey(p => new { p.Idcategoria, p.Idestabelecimento })
                .HasForeignKey(d => new { d.Idcategoria, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("alimento_ibfk_2");

            entity
                .HasOne(d => d.Organizacao)
                .WithMany(p => p.Alimentos)
                .HasPrincipalKey(p => new { p.Idorganizacao, p.Tipo })
                .HasForeignKey(d => new { d.Idestabelecimento, d.TipoOrg })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("alimento_ibfk_1");
        });

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.Idauditoria).HasName("PRIMARY");

            entity.ToTable("auditoria");

            entity.HasIndex(e => e.Idorganizacao, "idorganizacao");

            entity.HasIndex(e => e.Idusuario, "idusuario");

            entity.HasIndex(e => e.DataAcao, "idx_auditoria_data");

            entity.HasIndex(e => new { e.Entidade, e.Idregistro }, "idx_auditoria_entidade");

            entity.Property(e => e.Idauditoria).HasColumnName("idauditoria");
            entity.Property(e => e.Acao).HasMaxLength(100).HasColumnName("acao");
            entity
                .Property(e => e.DataAcao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_acao");
            entity.Property(e => e.Entidade).HasMaxLength(100).HasColumnName("entidade");
            entity.Property(e => e.Idorganizacao).HasColumnName("idorganizacao");
            entity.Property(e => e.Idregistro).HasMaxLength(50).HasColumnName("idregistro");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.ValorAnterior).HasMaxLength(500).HasColumnName("valor_anterior");
            entity.Property(e => e.ValorNovo).HasMaxLength(500).HasColumnName("valor_novo");

            entity
                .HasOne(d => d.IdorganizacaoNavigation)
                .WithMany(p => p.Auditoria)
                .HasForeignKey(d => d.Idorganizacao)
                .HasConstraintName("auditoria_ibfk_2");

            entity
                .HasOne(d => d.IdusuarioNavigation)
                .WithMany(p => p.Auditoria)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auditoria_ibfk_1");
        });

        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.Idcategoria).HasName("PRIMARY");

            entity.ToTable("categoria");

            entity
                .HasIndex(e => new { e.Idcategoria, e.Idestabelecimento }, "idcategoria")
                .IsUnique();

            entity.HasIndex(e => new { e.Idestabelecimento, e.TipoOrg }, "idestabelecimento");

            entity
                .HasIndex(e => new { e.Idestabelecimento, e.Nome }, "idestabelecimento_2")
                .IsUnique();

            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity
                .Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("ativo");
            entity.Property(e => e.Descricao).HasMaxLength(255).HasColumnName("descricao");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Nome).HasMaxLength(100).HasColumnName("nome");
            entity
                .Property(e => e.TipoOrg)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ESTABELECIMENTO'")
                .HasColumnName("tipo_org");

            entity
                .HasOne(d => d.Organizacao)
                .WithMany(p => p.Categoria)
                .HasPrincipalKey(p => new { p.Idorganizacao, p.Tipo })
                .HasForeignKey(d => new { d.Idestabelecimento, d.TipoOrg })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("categoria_ibfk_1");
        });

        modelBuilder.Entity<Doacao>(entity =>
        {
            entity.HasKey(e => e.Iddoacao).HasName("PRIMARY");

            entity.ToTable("doacao");

            entity.HasIndex(e => new { e.Iddoacao, e.Idestabelecimento }, "iddoacao").IsUnique();

            entity.HasIndex(e => new { e.Idestabelecimento, e.TipoOrgEstab }, "idestabelecimento");

            entity.HasIndex(e => new { e.Idinstituicao, e.TipoOrgInst }, "idinstituicao");

            entity.HasIndex(
                e => new { e.IdusuarioResponsavel, e.Idestabelecimento },
                "idusuario_responsavel"
            );

            entity.Property(e => e.Iddoacao).HasColumnName("iddoacao");
            entity
                .Property(e => e.DataAceite)
                .HasColumnType("datetime")
                .HasColumnName("data_aceite");
            entity
                .Property(e => e.DataConclusao)
                .HasColumnType("datetime")
                .HasColumnName("data_conclusao");
            entity
                .Property(e => e.DataCriacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_criacao");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Idinstituicao).HasColumnName("idinstituicao");
            entity.Property(e => e.IdusuarioResponsavel).HasColumnName("idusuario_responsavel");
            entity.Property(e => e.Observacao).HasMaxLength(500).HasColumnName("observacao");
            entity
                .Property(e => e.PrazoRetirada)
                .HasColumnType("datetime")
                .HasColumnName("prazo_retirada");
            entity
                .Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PENDENTE'")
                .HasColumnName("status");
            entity
                .Property(e => e.TipoOrgEstab)
                .HasMaxLength(20)
                .HasDefaultValueSql("'ESTABELECIMENTO'")
                .HasColumnName("tipo_org_estab");
            entity
                .Property(e => e.TipoOrgInst)
                .HasMaxLength(20)
                .HasDefaultValueSql("'INSTITUICAO'")
                .HasColumnName("tipo_org_inst");

            entity
                .HasOne(d => d.Organizacao)
                .WithMany(p => p.DoacaoOrganizacaos)
                .HasPrincipalKey(p => new { p.Idorganizacao, p.Tipo })
                .HasForeignKey(d => new { d.Idestabelecimento, d.TipoOrgEstab })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doacao_ibfk_1");

            entity
                .HasOne(d => d.OrganizacaoNavigation)
                .WithMany(p => p.DoacaoOrganizacaoNavigations)
                .HasPrincipalKey(p => new { p.Idorganizacao, p.Tipo })
                .HasForeignKey(d => new { d.Idinstituicao, d.TipoOrgInst })
                .HasConstraintName("doacao_ibfk_2");

            entity
                .HasOne(d => d.UsuarioOrganizacao)
                .WithMany(p => p.Doacaos)
                .HasForeignKey(d => new { d.IdusuarioResponsavel, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doacao_ibfk_3");
        });

        modelBuilder.Entity<Organizacao>(entity =>
        {
            entity.HasKey(e => e.Idorganizacao).HasName("PRIMARY");

            entity.ToTable("organizacao");

            entity.HasIndex(e => e.Cnpj, "cnpj").IsUnique();

            entity.HasIndex(e => new { e.Idorganizacao, e.Tipo }, "idorganizacao").IsUnique();

            entity.Property(e => e.Idorganizacao).HasColumnName("idorganizacao");
            entity.Property(e => e.Bairro).HasMaxLength(100).HasColumnName("bairro");
            entity.Property(e => e.CapacidadeAtendimento).HasColumnName("capacidade_atendimento");
            entity
                .Property(e => e.CapacidadeRecebimentoKg)
                .HasPrecision(12, 3)
                .HasColumnName("capacidade_recebimento_kg");
            entity.Property(e => e.Cep).HasMaxLength(8).HasColumnName("cep");
            entity.Property(e => e.Cidade).HasMaxLength(100).HasColumnName("cidade");
            entity.Property(e => e.Cnpj).HasMaxLength(14).HasColumnName("cnpj");
            entity.Property(e => e.Complemento).HasMaxLength(100).HasColumnName("complemento");
            entity
                .Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Descricao).HasMaxLength(500).HasColumnName("descricao");
            entity.Property(e => e.Email).HasMaxLength(150).HasColumnName("email");
            entity
                .Property(e => e.HorarioRecebimento)
                .HasMaxLength(100)
                .HasColumnName("horario_recebimento");
            entity.Property(e => e.Latitude).HasPrecision(10, 7).HasColumnName("latitude");
            entity.Property(e => e.Logradouro).HasMaxLength(150).HasColumnName("logradouro");
            entity.Property(e => e.Longitude).HasPrecision(10, 7).HasColumnName("longitude");
            entity.Property(e => e.NomeFantasia).HasMaxLength(150).HasColumnName("nome_fantasia");
            entity.Property(e => e.Numero).HasMaxLength(20).HasColumnName("numero");
            entity
                .Property(e => e.ObservacaoStatus)
                .HasMaxLength(500)
                .HasColumnName("observacao_status");
            entity.Property(e => e.PossuiRefrigeracao).HasColumnName("possui_refrigeracao");
            entity.Property(e => e.RazaoSocial).HasMaxLength(150).HasColumnName("razao_social");
            entity.Property(e => e.Responsavel).HasMaxLength(150).HasColumnName("responsavel");
            entity
                .Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDENTE'")
                .HasColumnName("status");
            entity.Property(e => e.Telefone).HasMaxLength(20).HasColumnName("telefone");
            entity.Property(e => e.Tipo).HasMaxLength(20).HasColumnName("tipo");
            entity
                .Property(e => e.TipoEstabelecimento)
                .HasMaxLength(50)
                .HasColumnName("tipo_estabelecimento");
            entity
                .Property(e => e.TipoInstituicao)
                .HasMaxLength(50)
                .HasColumnName("tipo_instituicao");
            entity.Property(e => e.Uf).HasMaxLength(2).IsFixedLength().HasColumnName("uf");
        });

        modelBuilder.Entity<Producao>(entity =>
        {
            entity.HasKey(e => e.Idproducao).HasName("PRIMARY");

            entity.ToTable("producao");

            entity.HasIndex(e => new { e.Idalimento, e.Idestabelecimento }, "idalimento");

            entity
                .HasIndex(e => new { e.Idproducao, e.Idestabelecimento }, "idproducao")
                .IsUnique();

            entity
                .HasIndex(
                    e => new
                    {
                        e.Idproducao,
                        e.Idalimento,
                        e.Idestabelecimento,
                    },
                    "idproducao_2"
                )
                .IsUnique();

            entity.HasIndex(e => new { e.Idusuario, e.Idestabelecimento }, "idusuario");

            entity.Property(e => e.Idproducao).HasColumnName("idproducao");
            entity
                .Property(e => e.CustoUnitario)
                .HasPrecision(12, 4)
                .HasColumnName("custo_unitario");
            entity
                .Property(e => e.DataProducao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_producao");
            entity.Property(e => e.Idalimento).HasColumnName("idalimento");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Observacao).HasMaxLength(255).HasColumnName("observacao");
            entity
                .Property(e => e.QuantidadeProduzida)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_produzida");

            entity
                .HasOne(d => d.Alimento)
                .WithMany(p => p.Producaos)
                .HasPrincipalKey(p => new { p.Idalimento, p.Idestabelecimento })
                .HasForeignKey(d => new { d.Idalimento, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("producao_ibfk_1");

            entity
                .HasOne(d => d.UsuarioOrganizacao)
                .WithMany(p => p.Producaos)
                .HasForeignKey(d => new { d.Idusuario, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("producao_ibfk_2");
        });

        modelBuilder.Entity<Sobra>(entity =>
        {
            entity.HasKey(e => e.Idsobra).HasName("PRIMARY");

            entity.ToTable("sobra");

            entity.HasIndex(e => new { e.Idalimento, e.Idestabelecimento }, "idalimento");

            entity.HasIndex(e => new { e.Iddoacao, e.Idestabelecimento }, "iddoacao");

            entity.HasIndex(
                e => new
                {
                    e.Idproducao,
                    e.Idalimento,
                    e.Idestabelecimento,
                },
                "idproducao"
            );

            entity.HasIndex(e => new { e.Idusuario, e.Idestabelecimento }, "idusuario");

            entity.HasIndex(
                e => new { e.IdusuarioAvaliador, e.Idestabelecimento },
                "idusuario_avaliador"
            );

            entity.Property(e => e.Idsobra).HasColumnName("idsobra");
            entity
                .Property(e => e.CondicaoAlimento)
                .HasMaxLength(30)
                .HasDefaultValueSql("'AGUARDANDO_AVALIACAO'")
                .HasColumnName("condicao_alimento");
            entity
                .Property(e => e.CondicaoArmazenamento)
                .HasMaxLength(150)
                .HasColumnName("condicao_armazenamento");
            entity
                .Property(e => e.DataAvaliacao)
                .HasColumnType("datetime")
                .HasColumnName("data_avaliacao");
            entity
                .Property(e => e.DataDescarte)
                .HasColumnType("datetime")
                .HasColumnName("data_descarte");
            entity
                .Property(e => e.DataRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_registro");
            entity.Property(e => e.Destino).HasMaxLength(50).HasColumnName("destino");
            entity.Property(e => e.EmbalagemAdequada).HasColumnName("embalagem_adequada");
            entity.Property(e => e.Idalimento).HasColumnName("idalimento");
            entity.Property(e => e.Iddoacao).HasColumnName("iddoacao");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Idproducao).HasColumnName("idproducao");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.IdusuarioAvaliador).HasColumnName("idusuario_avaliador");
            entity
                .Property(e => e.MotivoDescarte)
                .HasMaxLength(150)
                .HasColumnName("motivo_descarte");
            entity.Property(e => e.Observacao).HasMaxLength(500).HasColumnName("observacao");
            entity
                .Property(e => e.PrazoConsumo)
                .HasColumnType("datetime")
                .HasColumnName("prazo_consumo");
            entity
                .Property(e => e.QuantidadeDescartada)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_descartada");
            entity
                .Property(e => e.QuantidadeDoada)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_doada");
            entity
                .Property(e => e.QuantidadeSobra)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_sobra");
            entity.Property(e => e.Temperatura).HasPrecision(5, 2).HasColumnName("temperatura");

            entity
                .HasOne(d => d.Alimento)
                .WithMany(p => p.Sobras)
                .HasPrincipalKey(p => new { p.Idalimento, p.Idestabelecimento })
                .HasForeignKey(d => new { d.Idalimento, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sobra_ibfk_1");

            entity
                .HasOne(d => d.Doacao)
                .WithMany(p => p.Sobras)
                .HasPrincipalKey(p => new { p.Iddoacao, p.Idestabelecimento })
                .HasForeignKey(d => new { d.Iddoacao, d.Idestabelecimento })
                .HasConstraintName("sobra_ibfk_5");

            entity
                .HasOne(d => d.UsuarioOrganizacao)
                .WithMany(p => p.SobraUsuarioOrganizacaos)
                .HasForeignKey(d => new { d.Idusuario, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sobra_ibfk_3");

            entity
                .HasOne(d => d.UsuarioOrganizacaoNavigation)
                .WithMany(p => p.SobraUsuarioOrganizacaoNavigations)
                .HasForeignKey(d => new { d.IdusuarioAvaliador, d.Idestabelecimento })
                .HasConstraintName("sobra_ibfk_4");

            entity
                .HasOne(d => d.Producao)
                .WithMany(p => p.Sobras)
                .HasPrincipalKey(p => new
                {
                    p.Idproducao,
                    p.Idalimento,
                    p.Idestabelecimento,
                })
                .HasForeignKey(d => new
                {
                    d.Idproducao,
                    d.Idalimento,
                    d.Idestabelecimento,
                })
                .HasConstraintName("sobra_ibfk_2");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Idusuario).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.AceitouTermos).HasColumnName("aceitou_termos");
            entity
                .Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("ativo");
            entity
                .Property(e => e.DataAceiteTermos)
                .HasColumnType("datetime")
                .HasColumnName("data_aceite_termos");
            entity
                .Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.Email).HasMaxLength(150).HasColumnName("email");
            entity.Property(e => e.EmailVerificado).HasColumnName("email_verificado");
            entity.Property(e => e.IsAdminGeral).HasColumnName("is_admin_geral");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity.Property(e => e.SenhaHash).HasMaxLength(255).HasColumnName("senha_hash");
            entity.Property(e => e.Telefone).HasMaxLength(20).HasColumnName("telefone");
            entity
                .Property(e => e.UltimoAcesso)
                .HasColumnType("datetime")
                .HasColumnName("ultimo_acesso");
        });

        modelBuilder.Entity<UsuarioOrganizacao>(entity =>
        {
            entity
                .HasKey(e => new { e.Idusuario, e.Idorganizacao })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("usuario_organizacao");

            entity.HasIndex(e => new { e.Idorganizacao, e.TipoOrg }, "idorganizacao");

            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Idorganizacao).HasColumnName("idorganizacao");
            entity
                .Property(e => e.Ativo)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("ativo");
            entity
                .Property(e => e.DataVinculo)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_vinculo");
            entity.Property(e => e.Perfil).HasMaxLength(20).HasColumnName("perfil");
            entity.Property(e => e.TipoOrg).HasMaxLength(20).HasColumnName("tipo_org");

            entity
                .HasOne(d => d.IdusuarioNavigation)
                .WithMany(p => p.UsuarioOrganizacaos)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuario_organizacao_ibfk_1");

            entity
                .HasOne(d => d.Organizacao)
                .WithMany(p => p.UsuarioOrganizacaos)
                .HasPrincipalKey(p => new { p.Idorganizacao, p.Tipo })
                .HasForeignKey(d => new { d.Idorganizacao, d.TipoOrg })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuario_organizacao_ibfk_2");
        });

        modelBuilder.Entity<UsuarioToken>(entity =>
        {
            entity.HasKey(e => e.Idtoken).HasName("PRIMARY");

            entity.ToTable("usuario_token");

            entity.HasIndex(e => new { e.Idusuario, e.Tipo }, "idx_usuario_token_usuario");

            entity.HasIndex(e => e.TokenHash, "token_hash").IsUnique();

            entity.Property(e => e.Idtoken).HasColumnName("idtoken");
            entity
                .Property(e => e.DataCriacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_criacao");
            entity
                .Property(e => e.DataExpiracao)
                .HasColumnType("datetime")
                .HasColumnName("data_expiracao");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity.Property(e => e.Tipo).HasMaxLength(30).HasColumnName("tipo");
            entity
                .Property(e => e.TokenHash)
                .HasMaxLength(64)
                .IsFixedLength()
                .HasColumnName("token_hash");
            entity.Property(e => e.UsadoEm).HasColumnType("datetime").HasColumnName("usado_em");

            entity
                .HasOne(d => d.IdusuarioNavigation)
                .WithMany(p => p.UsuarioTokens)
                .HasForeignKey(d => d.Idusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuario_token_ibfk_1");
        });

        modelBuilder.Entity<Vendum>(entity =>
        {
            entity.HasKey(e => e.Idvenda).HasName("PRIMARY");

            entity.ToTable("venda");

            entity.HasIndex(e => new { e.Idalimento, e.Idestabelecimento }, "idalimento");

            entity.HasIndex(
                e => new
                {
                    e.Idproducao,
                    e.Idalimento,
                    e.Idestabelecimento,
                },
                "idproducao"
            );

            entity.HasIndex(e => new { e.Idusuario, e.Idestabelecimento }, "idusuario");

            entity.Property(e => e.Idvenda).HasColumnName("idvenda");
            entity
                .Property(e => e.DataVenda)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_venda");
            entity.Property(e => e.Idalimento).HasColumnName("idalimento");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Idproducao).HasColumnName("idproducao");
            entity.Property(e => e.Idusuario).HasColumnName("idusuario");
            entity
                .Property(e => e.QuantidadeVendida)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_vendida");
            entity.Property(e => e.ValorTotal).HasPrecision(12, 2).HasColumnName("valor_total");
            entity
                .Property(e => e.ValorUnitario)
                .HasPrecision(12, 4)
                .HasColumnName("valor_unitario");

            entity
                .HasOne(d => d.Alimento)
                .WithMany(p => p.Venda)
                .HasPrincipalKey(p => new { p.Idalimento, p.Idestabelecimento })
                .HasForeignKey(d => new { d.Idalimento, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("venda_ibfk_1");

            entity
                .HasOne(d => d.UsuarioOrganizacao)
                .WithMany(p => p.Venda)
                .HasForeignKey(d => new { d.Idusuario, d.Idestabelecimento })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("venda_ibfk_3");

            entity
                .HasOne(d => d.Producao)
                .WithMany(p => p.Venda)
                .HasPrincipalKey(p => new
                {
                    p.Idproducao,
                    p.Idalimento,
                    p.Idestabelecimento,
                })
                .HasForeignKey(d => new
                {
                    d.Idproducao,
                    d.Idalimento,
                    d.Idestabelecimento,
                })
                .HasConstraintName("venda_ibfk_2");
        });

        modelBuilder.Entity<VwEconomiaMensal>(entity =>
        {
            entity.HasNoKey().ToView("vw_economia_mensal");

            entity
                .Property(e => e.CustoDesperdicio)
                .HasPrecision(64, 2)
                .HasColumnName("custo_desperdicio");
            entity
                .Property(e => e.CustoReaproveitado)
                .HasPrecision(64, 2)
                .HasColumnName("custo_reaproveitado");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity
                .Property(e => e.Mes)
                .HasMaxLength(7)
                .HasColumnName("mes")
                .UseCollation("utf8mb4_0900_ai_ci");
            entity
                .Property(e => e.TotalDescartado)
                .HasPrecision(56, 3)
                .HasColumnName("total_descartado");
            entity
                .Property(e => e.TotalProduzido)
                .HasPrecision(34, 3)
                .HasColumnName("total_produzido");
        });

        modelBuilder.Entity<VwResumoProducao>(entity =>
        {
            entity.HasNoKey().ToView("vw_resumo_producao");

            entity.Property(e => e.Alimento).HasMaxLength(150).HasColumnName("alimento");
            entity.Property(e => e.Categoria).HasMaxLength(100).HasColumnName("categoria");
            entity
                .Property(e => e.CustoDesperdicio)
                .HasPrecision(42, 2)
                .HasColumnName("custo_desperdicio");
            entity
                .Property(e => e.CustoReaproveitado)
                .HasPrecision(42, 2)
                .HasColumnName("custo_reaproveitado");
            entity
                .Property(e => e.DataProducao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("data_producao");
            entity.Property(e => e.Idalimento).HasColumnName("idalimento");
            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity.Property(e => e.Idestabelecimento).HasColumnName("idestabelecimento");
            entity.Property(e => e.Idproducao).HasColumnName("idproducao");
            entity
                .Property(e => e.QuantidadeDescartada)
                .HasPrecision(34, 3)
                .HasColumnName("quantidade_descartada");
            entity
                .Property(e => e.QuantidadeDoada)
                .HasPrecision(34, 3)
                .HasColumnName("quantidade_doada");
            entity
                .Property(e => e.QuantidadeProduzida)
                .HasPrecision(12, 3)
                .HasColumnName("quantidade_produzida");
            entity
                .Property(e => e.QuantidadeSobra)
                .HasPrecision(34, 3)
                .HasColumnName("quantidade_sobra");
            entity
                .Property(e => e.QuantidadeVendida)
                .HasPrecision(34, 3)
                .HasColumnName("quantidade_vendida");
            entity
                .Property(e => e.TipoItem)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ALIMENTO'")
                .HasColumnName("tipo_item");
        });

        modelBuilder.Entity<VwStatusOrganizaco>(entity =>
        {
            entity.HasNoKey().ToView("vw_status_organizacoes");

            entity.Property(e => e.Idorganizacao).HasColumnName("idorganizacao");
            entity.Property(e => e.ItensDoados).HasColumnName("itens_doados");
            entity.Property(e => e.Nome).HasMaxLength(150).HasColumnName("nome");
            entity
                .Property(e => e.ObservacaoStatus)
                .HasMaxLength(500)
                .HasColumnName("observacao_status");
            entity
                .Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDENTE'")
                .HasColumnName("status");
            entity.Property(e => e.Tipo).HasMaxLength(20).HasColumnName("tipo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
