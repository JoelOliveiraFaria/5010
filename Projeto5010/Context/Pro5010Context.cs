using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Models;

namespace Projeto5010.Context;

public partial class Pro5010Context : DbContext
{
    public Pro5010Context()
    {
    }

    public Pro5010Context(DbContextOptions<Pro5010Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Angariacao> Angariacao { get; set; }

    public virtual DbSet<AngariacaoImagem> AngariacaoImagem { get; set; }

    public virtual DbSet<CodigoPostal> CodigoPostal { get; set; }

    public virtual DbSet<Distrito> Distrito { get; set; }

    public virtual DbSet<Doacao> Doacao { get; set; }

    public virtual DbSet<Leilao> Leilao { get; set; }

    public virtual DbSet<LeilaoImagem> LeilaoImagem { get; set; }

    public virtual DbSet<Licitacao> Licitacao { get; set; }

    public virtual DbSet<Localidade> Localidade { get; set; }

    public virtual DbSet<Reclamacao> Reclamacao { get; set; }

    public virtual DbSet<Tickets> Tickets { get; set; }

    public virtual DbSet<Utilizador> Utilizador { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Angariacao>(entity =>
        {
            entity.HasKey(e => e.AngariacaoId).HasName("PK__Angariac__B61134235BC26848");

            entity.Property(e => e.AngariacaoId).HasColumnName("AngariacaoID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Angariacao)
                .HasForeignKey(d => d.UtilizadorId)
                .HasConstraintName("FK__Angariaca__Utili__5629CD9C");
        });

        modelBuilder.Entity<AngariacaoImagem>(entity =>
        {
            entity.HasKey(e => e.ImagemId).HasName("PK__Angariac__0CBF2ACEEFB0557A");

            entity.Property(e => e.ImagemId).HasColumnName("ImagemID");
            entity.Property(e => e.AngariacaoId).HasColumnName("AngariacaoID");
            entity.Property(e => e.Path)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Angariacao).WithMany(p => p.AngariacaoImagem)
                .HasForeignKey(d => d.AngariacaoId)
                .HasConstraintName("FK__Angariaca__Angar__59063A47");
        });

        modelBuilder.Entity<CodigoPostal>(entity =>
        {
            entity.HasKey(e => e.CodigoPostal1).HasName("PK__CodigoPo__B3F46974477F1C89");

            entity.HasIndex(e => e.CodigoPostal1, "UQ__CodigoPo__B3F469758BDFABD3").IsUnique();

            entity.Property(e => e.CodigoPostal1)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("CodigoPostal");

            entity.HasOne(d => d.Localidade).WithMany(p => p.CodigoPostal)
                .HasForeignKey(d => d.LocalidadeId)
                .HasConstraintName("FK__CodigoPos__Local__4F7CD00D");
        });

        modelBuilder.Entity<Distrito>(entity =>
        {
            entity.HasKey(e => e.DistritoId).HasName("PK__Distrito__BE6ADABDF597908A");

            entity.Property(e => e.DistritoId).HasColumnName("DistritoID");
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Doacao>(entity =>
        {
            entity.HasKey(e => e.DoacaoId).HasName("PK__Doacao__24654A00E136EFD3");

            entity.Property(e => e.DoacaoId).HasColumnName("DoacaoID");
            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");

            entity.HasOne(d => d.Angariacao).WithMany(p => p.Doacao)
                .HasForeignKey(d => d.AngariacaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doacao__Angariac__5CD6CB2B");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Doacao)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doacao__Utilizad__5BE2A6F2");
        });

        modelBuilder.Entity<Leilao>(entity =>
        {
            entity.HasKey(e => e.LeilaoId).HasName("PK__Leilao__FC895CA1419A3ED8");

            entity.Property(e => e.LeilaoId).HasColumnName("LeilaoID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Leilao)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Leilao__Utilizad__5FB337D6");
        });

        modelBuilder.Entity<LeilaoImagem>(entity =>
        {
            entity.HasKey(e => e.ImagemId).HasName("PK__LeilaoIm__0CBF2ACED3805986");

            entity.Property(e => e.ImagemId).HasColumnName("ImagemID");
            entity.Property(e => e.LeilaoId).HasColumnName("LeilaoID");
            entity.Property(e => e.Path)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Leilao).WithMany(p => p.LeilaoImagem)
                .HasForeignKey(d => d.LeilaoId)
                .HasConstraintName("FK__LeilaoIma__Leila__628FA481");
        });

        modelBuilder.Entity<Licitacao>(entity =>
        {
            entity.HasKey(e => e.LicitacaoId).HasName("PK__Licitaca__E22964CD724269A5");

            entity.Property(e => e.LicitacaoId).HasColumnName("LicitacaoID");
            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");

            entity.HasOne(d => d.Leilao).WithMany(p => p.Licitacao)
                .HasForeignKey(d => d.LeilaoId)
                .HasConstraintName("FK__Licitacao__Leila__66603565");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Licitacao)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Licitacao__Utili__656C112C");
        });

        modelBuilder.Entity<Localidade>(entity =>
        {
            entity.HasKey(e => e.LocalidadeId).HasName("PK__Localida__4C0E1EAA24E44462");

            entity.Property(e => e.LocalidadeId).HasColumnName("LocalidadeID");
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Distrito).WithMany(p => p.Localidade)
                .HasForeignKey(d => d.DistritoId)
                .HasConstraintName("FK__Localidad__Distr__4BAC3F29");
        });

        modelBuilder.Entity<Reclamacao>(entity =>
        {
            entity.HasKey(e => e.ReclamacaoId).HasName("PK__Reclamac__EAB68D8E16EA6618");

            entity.Property(e => e.ReclamacaoId).HasColumnName("ReclamacaoID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");

            entity.HasOne(d => d.Tickets).WithMany(p => p.Reclamacao)
                .HasForeignKey(d => d.TicketsId)
                .HasConstraintName("FK__Reclamaca__Ticke__6EF57B66");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Reclamacao)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reclamaca__Utili__6E01572D");
        });

        modelBuilder.Entity<Tickets>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__Tickets__712CC627DD289F0E");

            entity.Property(e => e.TicketId).HasColumnName("TicketID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Detalhes)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Importancia).HasDefaultValue(0);
            entity.Property(e => e.Local)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.SuporteId).HasColumnName("SuporteID");
            entity.Property(e => e.Titulo)
                .HasMaxLength(80)
                .IsUnicode(false);

            entity.HasOne(d => d.LocalNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.Local)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ticket_CodigoPostal");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.SuporteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tickets__Suporte__6A30C649");
        });

        modelBuilder.Entity<Utilizador>(entity =>
        {
            entity.HasKey(e => e.UtilizadorId).HasName("PK__Utilizad__90F8E1C84DCD18F3");

            entity.HasIndex(e => e.Email, "UQ__Utilizad__A9D10534C7183CDA").IsUnique();

            entity.Property(e => e.UtilizadorId).HasColumnName("UtilizadorID");
            entity.Property(e => e.CodigoPostal)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.Contato)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsSupport).HasColumnName("isSupport");
            entity.Property(e => e.Morada)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Password).HasMaxLength(72);

            entity.HasOne(d => d.CodigoPostalNavigation).WithMany(p => p.Utilizador)
                .HasForeignKey(d => d.CodigoPostal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Utilizado__Codig__534D60F1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
