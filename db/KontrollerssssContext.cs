using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace kontrollersssss.db;

public partial class KontrollerssssContext : DbContext
{
    public KontrollerssssContext()
    {
    }

    public KontrollerssssContext(DbContextOptions<KontrollerssssContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kross> Krosses { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("userid=student;password=student;database=kontrollerssss;server=192.168.200.13", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.3.39-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Kross>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Kross");

            entity.HasIndex(e => e.IdOrders, "FK_Kross_Orders_Id");

            entity.HasIndex(e => e.Idtovar, "FK_Kross_tovar_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Count).HasColumnType("int(11)");
            entity.Property(e => e.IdOrders).HasColumnType("int(11)");
            entity.Property(e => e.Idtovar).HasColumnType("int(11)");

            entity.HasOne(d => d.IdOrdersNavigation).WithMany(p => p.Krosses)
                .HasForeignKey(d => d.IdOrders)
                .HasConstraintName("FK_Kross_Orders_Id");

            entity.HasOne(d => d.IdtovarNavigation).WithMany(p => p.Krosses)
                .HasForeignKey(d => d.Idtovar)
                .HasConstraintName("FK_Kross_tovar_Id");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.UserId, "FK_Orders_users_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.House)
                .HasMaxLength(255)
                .HasColumnName("house");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(255)
                .HasColumnName("paymentMethod");
            entity.Property(e => e.PostalCode)
                .HasMaxLength(255)
                .HasColumnName("postalCode");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .HasColumnName("street");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("userId");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_users_Id");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tovar");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Price).HasPrecision(19, 2);
            entity.Property(e => e.Tittle).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.Firstname).HasMaxLength(255);
            entity.Property(e => e.Info).HasMaxLength(255);
            entity.Property(e => e.Lastname).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(25);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
