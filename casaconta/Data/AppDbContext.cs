using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using casaconta.Models;

namespace casaconta.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Lancamento> Lancamentos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_categorias");

            entity.Property(e => e.Ativa).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<Lancamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_lancamentos");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Lancamentos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_lancamentos_categoria");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Lancamentos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_lancamentos_usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_usuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
