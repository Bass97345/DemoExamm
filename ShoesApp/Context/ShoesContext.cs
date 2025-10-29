using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ShoesApp.Models;

namespace ShoesApp.Context;

public partial class ShoesContext : DbContext
{
    public ShoesContext()
    {
    }

    public ShoesContext(DbContextOptions<ShoesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adress> Adresses { get; set; }

    public virtual DbSet<Good>? Goods { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<User> Users { get; set; }
    //public object Good { get; internal set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Shoes;Username=postgres;Password=lil801mm");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adress>(entity =>
        {
            entity.HasKey(e => e.AdressId).HasName("_Adres__pk");

            entity.ToTable("Adress");

            entity.Property(e => e.AdressId)
                .HasDefaultValueSql("nextval('\"Adress_AdressId_seq\"'::regclass)")
                .HasColumnName("AdressID");
        });

        modelBuilder.Entity<Good>(entity =>
        {
            entity.HasKey(e => e.GoodsId).HasName("Goods_pkey");

            entity.Property(e => e.GoodsId).HasColumnName("goods_id");
            entity.Property(e => e.Art)
                .HasColumnType("character varying")
                .HasColumnName("art");
            entity.Property(e => e.CategoryGoods)
                .HasColumnType("character varying")
                .HasColumnName("category_goods");
            entity.Property(e => e.Creator)
                .HasColumnType("character varying")
                .HasColumnName("creator");
            entity.Property(e => e.CurDiscount).HasColumnName("cur_discount");
            entity.Property(e => e.Desc)
                .HasColumnType("character varying")
                .HasColumnName("desc");
            entity.Property(e => e.Dimmenshion)
                .HasColumnType("character varying")
                .HasColumnName("dimmenshion");
            entity.Property(e => e.GoodsName)
                .HasColumnType("character varying")
                .HasColumnName("goods_name");
            entity.Property(e => e.Photo)
                .HasColumnType("character varying")
                .HasColumnName("photo");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Supplier)
                .HasColumnType("character varying")
                .HasColumnName("supplier");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrserId).HasName("_Orders__pk");

            entity.Property(e => e.AdressId).HasColumnName("AdressID");
            entity.Property(e => e.Art).HasMaxLength(250);
            entity.Property(e => e.Code).ValueGeneratedOnAdd();
            entity.Property(e => e.Statuse).HasMaxLength(250);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Adress).WithMany(p => p.Orders)
                .HasForeignKey(d => d.AdressId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_AdressID_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Orders_UserID_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("_Users__pk");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Login).HasMaxLength(250);
            entity.Property(e => e.Name).HasMaxLength(250);
            entity.Property(e => e.Password).HasMaxLength(250);
            entity.Property(e => e.Role).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
