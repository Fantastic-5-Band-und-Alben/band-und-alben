using BandService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BandService.Api.Data;

/// <summary>
/// Zugriff auf die Datenbank mit Entity Framework Core. Wird nur vom Repository benutzt.
/// </summary>
public class BandDbContext(DbContextOptions<BandDbContext> options) : DbContext(options)
{
    public DbSet<Band> Bands => Set<Band>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Band>(band =>
        {
            band.ToTable("bands");
            band.HasKey(b => b.Id);
            band.Property(b => b.Name).HasMaxLength(100).IsRequired();
            band.Property(b => b.Genre).HasMaxLength(50).IsRequired();
        });
    }
}
