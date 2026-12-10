using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MinBokhandelApp.Models;

namespace MinBokhandelApp.Data;

public partial class MinBokhandelContext : DbContext
{
    public MinBokhandelContext(DbContextOptions<MinBokhandelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Betalningar> Betalningars { get; set; }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Böcker> Böckers { get; set; }

    public virtual DbSet<Författare> Författares { get; set; }

    public virtual DbSet<Kunder> Kunders { get; set; }

    public virtual DbSet<Kundöversikt> Kundöversikts { get; set; }

    public virtual DbSet<LagerSaldo> LagerSaldos { get; set; }

    public virtual DbSet<Leverantörer> Leverantörers { get; set; }

    public virtual DbSet<Orderrader> Orderraders { get; set; }

    public virtual DbSet<Ordrar> Ordrars { get; set; }

    public virtual DbSet<TitlarPerFörfattare> TitlarPerFörfattares { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Betalningar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Betalnin__3214EC073493A410");

            entity.ToTable("Betalningar");

            entity.Property(e => e.Belopp)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("belopp");
            entity.Property(e => e.Betalningsmetod)
                .HasMaxLength(15)
                .HasColumnName("betalningsmetod");

            entity.HasOne(d => d.Order).WithMany(p => p.Betalningars)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Betalningar_Ordrar");
        });

        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Butiker__3214EC077BE417D7");

            entity.ToTable("Butiker");

            entity.Property(e => e.Adress).HasMaxLength(50);
            entity.Property(e => e.Namn)
                .HasMaxLength(20)
                .HasColumnName("namn");
            entity.Property(e => e.Ort).HasMaxLength(50);
            entity.Property(e => e.Postnummer).HasMaxLength(5);
        });

        modelBuilder.Entity<Böcker>(entity =>
        {
            entity.HasKey(e => e.Isbn13).HasName("PK__Böcker__3BF79E03634B621F");

            entity.ToTable("Böcker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Språk).HasMaxLength(30);
            entity.Property(e => e.Titel).HasMaxLength(50);
        });

        modelBuilder.Entity<Författare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Författa__3214EC070FE24833");

            entity.ToTable("Författare");

            entity.Property(e => e.Efternamn).HasMaxLength(20);
            entity.Property(e => e.Förnamn).HasMaxLength(20);

            entity.HasMany(d => d.Isbns).WithMany(p => p.Författares)
                .UsingEntity<Dictionary<string, object>>(
                    "Bokförfattare",
                    r => r.HasOne<Böcker>().WithMany()
                        .HasForeignKey("Isbn")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Bokförfatt__Isbn__73BA3083"),
                    l => l.HasOne<Författare>().WithMany()
                        .HasForeignKey("FörfattareId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Bokförfat__Förfa__72C60C4A"),
                    j =>
                    {
                        j.HasKey("FörfattareId", "Isbn").HasName("PK__Bokförfa__8966081D343A892B");
                        j.ToTable("Bokförfattare");
                        j.IndexerProperty<string>("Isbn")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength();
                    });
        });

        modelBuilder.Entity<Kunder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kunder__3214EC074B6C71D7");

            entity.ToTable("Kunder");

            entity.HasIndex(e => e.Epostadress, "UQ_Kunder_Epostadress").IsUnique();

            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Epostadress).HasMaxLength(254);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
            entity.Property(e => e.Mobilnummer).HasMaxLength(20);
        });

        modelBuilder.Entity<Kundöversikt>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Kundöversikt");

            entity.Property(e => e.Betalningsstatus)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
            entity.Property(e => e.TotaltBetalat).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.TotaltOrdervärde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.ÅterståendeBelopp).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<LagerSaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn }).HasName("PK__LagerSal__1191B8F41B11B15D");

            entity.ToTable("LagerSaldo");

            entity.Property(e => e.Isbn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN");

            entity.HasOne(d => d.Butik).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lagersaldo_Butiker");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lagersaldo_Böcker");
        });

        modelBuilder.Entity<Leverantörer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Leverant__3214EC075DF83802");

            entity.ToTable("Leverantörer");

            entity.HasIndex(e => e.Organisationsnummer, "UQ_Leverantörer_Organisationsnummer").IsUnique();

            entity.Property(e => e.Adress).HasMaxLength(100);
            entity.Property(e => e.Epostadress).HasMaxLength(254);
            entity.Property(e => e.Mobilnummer).HasMaxLength(20);
            entity.Property(e => e.Namn).HasMaxLength(100);
            entity.Property(e => e.Organisationsnummer).HasMaxLength(20);
            entity.Property(e => e.Ort).HasMaxLength(50);
            entity.Property(e => e.Postnummer).HasMaxLength(20);

            entity.HasMany(d => d.Isbn13s).WithMany(p => p.Leverantörs)
                .UsingEntity<Dictionary<string, object>>(
                    "LeverantörBöcker",
                    r => r.HasOne<Böcker>().WithMany()
                        .HasForeignKey("Isbn13")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Leverantö__ISBN1__0A9D95DB"),
                    l => l.HasOne<Leverantörer>().WithMany()
                        .HasForeignKey("LeverantörId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Leverantö__Lever__09A971A2"),
                    j =>
                    {
                        j.HasKey("LeverantörId", "Isbn13").HasName("PK__Leverant__CA8111D91F8A9ED8");
                        j.ToTable("LeverantörBöcker");
                        j.IndexerProperty<string>("Isbn13")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN13");
                    });
        });

        modelBuilder.Entity<Orderrader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Orderrad__3214EC07DBA4A327");

            entity.ToTable("Orderrader");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.PrisVidKöp).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Isbn13Navigation).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.Isbn13)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Böcker");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Ordrar");
        });

        modelBuilder.Entity<Ordrar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ordrar__3214EC07E36307B3");

            entity.ToTable("Ordrar");

            entity.Property(e => e.Orderstatus).HasMaxLength(50);

            entity.HasOne(d => d.Kund).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.KundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ordrar_kunder");
        });

        modelBuilder.Entity<TitlarPerFörfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerFörfattare");

            entity.Property(e => e.Lagervärde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn).HasMaxLength(41);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
