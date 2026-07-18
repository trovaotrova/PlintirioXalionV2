using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Entities;

namespace PlintirioXalionV2.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pelatis> Pelates => Set<Pelatis>();

    public DbSet<Paraggelia> Paraggelies => Set<Paraggelia>();

    public DbSet<Xali> Xalia => Set<Xali>();

    public DbSet<Pliromi> Pliromes => Set<Pliromi>();

    public DbSet<Katagrafi> Katagrafes => Set<Katagrafi>();

    public DbSet<Dromologio> Dromologia => Set<Dromologio>();

    public DbSet<DromologioStasi> DromologioStaseis =>
        Set<DromologioStasi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurePelatis(modelBuilder);
        ConfigureParaggelia(modelBuilder);
        ConfigureXali(modelBuilder);
        ConfigurePliromi(modelBuilder);
        ConfigureKatagrafi(modelBuilder);
        ConfigureDromologio(modelBuilder);
        ConfigureDromologioStasi(modelBuilder);
    }

    private static void ConfigurePelatis(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Pelatis>();

        entity.ToTable("Pelatis");

        entity.HasKey(x => x.PelatisId);

        entity.Property(x => x.Onomateponymo)
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(x => x.Tilefono1)
            .HasMaxLength(30)
            .IsRequired();

        entity.Property(x => x.Tilefono2)
            .HasMaxLength(30);

        entity.Property(x => x.Perioxi)
            .HasMaxLength(100);

        entity.Property(x => x.Diefthinsi)
            .HasMaxLength(250);

        entity.Property(x => x.KatigoriaPerioxis)
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(x => x.Paratiriseis)
            .HasMaxLength(500);
    }

    private static void ConfigureParaggelia(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Paraggelia>();

        entity.ToTable("Paraggelia");
        entity.Property(x => x.DilomenaTemaxia)
    .IsRequired();

        entity.Property(x => x.ProorizetaiGiaFylaxi)
            .IsRequired();
        entity.HasKey(x => x.ParaggeliaId);

        entity.Property(x => x.KodikosXalion)
            .HasMaxLength(4)
            .IsUnicode(false)
            .IsRequired();

        entity.Property(x => x.Katastasi)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        entity.Property(x => x.Ekptosi)
            .HasPrecision(10, 2);

        entity.Property(x => x.Paratiriseis)
            .HasMaxLength(500);

        entity.HasOne(x => x.Pelatis)
            .WithMany(x => x.Paraggelies)
            .HasForeignKey(x => x.PelatisId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureXali(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Xali>();

        entity.ToTable("Xali");

        entity.HasKey(x => x.XaliId);
        entity.Property(x => x.TyposTemaxiou)
    .HasConversion<string>()
    .HasMaxLength(20)
    .IsRequired();

        entity.Property(x => x.Perigrafi)
            .HasMaxLength(150);

        entity.Property(x => x.Platos)
            .HasPrecision(8, 2);

        entity.Property(x => x.Mikos)
            .HasPrecision(8, 2);

        entity.Property(x => x.TimiAnaTm)
            .HasPrecision(10, 2);

        entity.Property(x => x.TimiFylaxisAnaTm)
            .HasPrecision(10, 2);

        entity.Property(x => x.Paratiriseis)
            .HasMaxLength(500);

        entity.HasOne(x => x.Paraggelia)
            .WithMany(x => x.Xalia)
            .HasForeignKey(x => x.ParaggeliaId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigurePliromi(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Pliromi>();

        entity.ToTable("Pliromi");

        entity.HasKey(x => x.PliromiId);

        entity.Property(x => x.Poso)
            .HasPrecision(10, 2);

        entity.Property(x => x.TroposPliromis)
            .HasMaxLength(50);

        entity.Property(x => x.Paratiriseis)
            .HasMaxLength(300);

        entity.HasOne(x => x.Paraggelia)
            .WithMany(x => x.Pliromes)
            .HasForeignKey(x => x.ParaggeliaId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureKatagrafi(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Katagrafi>();

        entity.ToTable("Katagrafi");

        entity.HasKey(x => x.KatagrafiId);

        entity.Property(x => x.TyposKatagrafis)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(x => x.Katastasi)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        entity.Property(x => x.EnallaktikiPerioxi)
            .HasMaxLength(100);

        entity.Property(x => x.EnallaktikiDiefthinsi)
            .HasMaxLength(250);

        entity.Property(x => x.Sxolio)
            .HasMaxLength(700);

        entity.Property(x => x.SxolioOloklirosis)
            .HasMaxLength(700);

        entity.HasOne(x => x.Pelatis)
            .WithMany(x => x.Katagrafes)
            .HasForeignKey(x => x.PelatisId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Paraggelia)
            .WithMany(x => x.Katagrafes)
            .HasForeignKey(x => x.ParaggeliaId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureDromologio(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Dromologio>();

        entity.ToTable("Dromologio");

        entity.HasKey(x => x.DromologioId);

        entity.HasIndex(x => x.Imerominia)
            .IsUnique();

        entity.Property(x => x.Sxolio)
            .HasMaxLength(500);
    }

    private static void ConfigureDromologioStasi(
        ModelBuilder modelBuilder)
    {

        var entity = modelBuilder.Entity<DromologioStasi>();

        entity.ToTable("DromologioStasi");

        entity.HasKey(x => x.DromologioStasiId);

        entity.Property(x => x.PosoPouEispraktike)
            .HasPrecision(10, 2);

        entity.Property(x => x.SxolioDromologiou)
            .HasMaxLength(500);

        entity.Property(x => x.SxolioOloklirosis)
            .HasMaxLength(700);

        entity.HasOne(x => x.Dromologio)
            .WithMany(x => x.Staseis)
            .HasForeignKey(x => x.DromologioId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(x => x.Katagrafi)
            .WithMany(x => x.Staseis)
            .HasForeignKey(x => x.KatagrafiId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}