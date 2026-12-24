
using Microsoft.EntityFrameworkCore;
using TelevisionCatalog.Web.Models;

namespace TelevisionCatalog.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Television> Televisions => Set<Television>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<DisplayTechnology> DisplayTechnologies => Set<DisplayTechnology>();
    public DbSet<Resolution> Resolutions => Set<Resolution>();
    public DbSet<TelevisionOperatingSystem> OperatingSystems => Set<TelevisionOperatingSystem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Television>(entity =>
        {
            entity.ToTable("televisions");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(x => x.TechnologyId).HasColumnName("technology_id");
            entity.Property(x => x.ResolutionId).HasColumnName("resolution_id");
            entity.Property(x => x.OsId).HasColumnName("os_id");

            entity.Property(x => x.Model).HasColumnName("model");
            entity.Property(x => x.Diagonal).HasColumnName("diagonal");
            entity.Property(x => x.Price).HasColumnName("price");
            entity.Property(x => x.ProductionYear).HasColumnName("production_year");
            
            // Связь с производителями
            entity.HasOne<Manufacturer>()
                .WithMany()
                .HasForeignKey(x => x.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с технологиями экранов
            entity.HasOne<DisplayTechnology>()
                .WithMany()
                .HasForeignKey(x => x.TechnologyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с разрешениями
            entity.HasOne<Resolution>()
                .WithMany()
                .HasForeignKey(x => x.ResolutionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с операционными системами
            entity.HasOne<TelevisionOperatingSystem>()
                .WithMany()
                .HasForeignKey(x => x.OsId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("manufacturers");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name).HasColumnName("name");
        });

        modelBuilder.Entity<DisplayTechnology>(entity =>
        {
            entity.ToTable("display_technologies");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Resolution>(entity =>
        {
            entity.ToTable("resolutions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Width).HasColumnName("width");
            entity.Property(x => x.Height).HasColumnName("height");
        });

        modelBuilder.Entity<TelevisionOperatingSystem>(entity =>
        {
            entity.ToTable("operating_systems");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name).HasColumnName("name");
        });
    }
}
