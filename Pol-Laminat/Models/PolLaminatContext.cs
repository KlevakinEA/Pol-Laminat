using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Pol_Laminat.Models;

public partial class PolLaminatContext : DbContext
{
    public PolLaminatContext()
    {
    }

    public PolLaminatContext(DbContextOptions<PolLaminatContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCoefficient> ProductCoefficients { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=DESKTOP-K4JARSC;Database=Pol-Laminat;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MId).HasName("PK_Material_1");

            entity.ToTable("Material");

            entity.Property(e => e.MId).HasColumnName("M_ID");
            entity.Property(e => e.MDefectRate).HasColumnName("M_Defect_rate");
            entity.Property(e => e.MType)
                .HasMaxLength(255)
                .HasColumnName("M_Type");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => new { e.OPArticle, e.OPaId, e.ODate });

            entity.ToTable("Order");

            entity.Property(e => e.OPArticle).HasColumnName("O_P_Article");
            entity.Property(e => e.OPaId).HasColumnName("O_Pa_ID");
            entity.Property(e => e.ODate)
                .HasColumnType("datetime")
                .HasColumnName("O_Date");
            entity.Property(e => e.ONumber).HasColumnName("O_Number");

            entity.HasOne(d => d.OPArticleNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OPArticle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Product");

            entity.HasOne(d => d.OPa).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OPaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Partner");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.PaId);

            entity.ToTable("Partner");

            entity.Property(e => e.PaId).HasColumnName("Pa_ID");
            entity.Property(e => e.PaDirector)
                .HasMaxLength(255)
                .HasColumnName("Pa_Director");
            entity.Property(e => e.PaEmail)
                .HasMaxLength(255)
                .HasColumnName("Pa_Email");
            entity.Property(e => e.PaLegalAddress)
                .HasMaxLength(255)
                .HasColumnName("Pa_Legal_address");
            entity.Property(e => e.PaName)
                .HasMaxLength(255)
                .HasColumnName("Pa_Name");
            entity.Property(e => e.PaPhoneNumber).HasColumnName("Pa_Phone_number");
            entity.Property(e => e.PaRating).HasColumnName("Pa_Rating");
            entity.Property(e => e.PaTin).HasColumnName("Pa_TIN");
            entity.Property(e => e.PaType)
                .HasMaxLength(255)
                .HasColumnName("Pa_Type");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.PArticleNumber);

            entity.ToTable("Product");

            entity.Property(e => e.PArticleNumber)
                .ValueGeneratedNever()
                .HasColumnName("P_Article_number");
            entity.Property(e => e.PMinimalCost).HasColumnName("P_Minimal_cost");
            entity.Property(e => e.PName)
                .HasMaxLength(255)
                .HasColumnName("P_Name");
            entity.Property(e => e.PPcType).HasColumnName("P_Pc_Type");

            entity.HasOne(d => d.PPcTypeNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.PPcType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Product_coefficient");
        });

        modelBuilder.Entity<ProductCoefficient>(entity =>
        {
            entity.HasKey(e => e.PcId).HasName("PK_Product_coefficient_1");

            entity.ToTable("Product_coefficient");

            entity.Property(e => e.PcId).HasColumnName("Pc_ID");
            entity.Property(e => e.PcCoefficient).HasColumnName("Pc_Coefficient");
            entity.Property(e => e.PcType)
                .HasMaxLength(255)
                .HasColumnName("Pc_Type");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
