using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Prüfung2.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Klasse> Klasses { get; set; }

    public virtual DbSet<Lehrer> Lehrers { get; set; }

    public virtual DbSet<Schulzimmer> Schulzimmers { get; set; }

    public virtual DbSet<Stundenplan> Stundenplans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Stundenplan;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klasse>(entity =>
        {
            entity.HasKey(e => e.KlasseId).HasName("PK__Klasse__A8588F98AB0BE7D8");

            entity.ToTable("Klasse");

            entity.HasIndex(e => e.Bezeichnung, "UQ__Klasse__8FB64A0A33AC048E").IsUnique();

            entity.Property(e => e.KlasseId).HasColumnName("KlasseID");
            entity.Property(e => e.Bezeichnung).HasMaxLength(20);
        });

        modelBuilder.Entity<Lehrer>(entity =>
        {
            entity.HasKey(e => e.LehrerId).HasName("PK__Lehrer__08F2AB50D243FA59");

            entity.ToTable("Lehrer");

            entity.Property(e => e.LehrerId).HasColumnName("LehrerID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Schulzimmer>(entity =>
        {
            entity.HasKey(e => e.SchulzimmerId).HasName("PK__Schulzim__291EFCFFCB3EE6B4");

            entity.ToTable("Schulzimmer");

            entity.HasIndex(e => e.Raum, "UQ__Schulzim__DF9769D6DF835565").IsUnique();

            entity.Property(e => e.SchulzimmerId).HasColumnName("SchulzimmerID");
            entity.Property(e => e.Raum).HasMaxLength(20);
        });

        modelBuilder.Entity<Stundenplan>(entity =>
        {
            entity.HasKey(e => e.StundenplanId).HasName("PK__Stundenp__121670BC8C53AD83");

            entity.ToTable("Stundenplan");

            entity.Property(e => e.StundenplanId).HasColumnName("StundenplanID");
            entity.Property(e => e.KlasseId).HasColumnName("KlasseID");
            entity.Property(e => e.LehrerId).HasColumnName("LehrerID");
            entity.Property(e => e.SchulzimmerId).HasColumnName("SchulzimmerID");

            entity.HasOne(d => d.Klasse).WithMany(p => p.Stundenplans)
                .HasForeignKey(d => d.KlasseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplan_Klasse");

            entity.HasOne(d => d.Lehrer).WithMany(p => p.Stundenplans)
                .HasForeignKey(d => d.LehrerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplan_Lehrer");

            entity.HasOne(d => d.Schulzimmer).WithMany(p => p.Stundenplans)
                .HasForeignKey(d => d.SchulzimmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stundenplan_Schulzimmer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
