using System.Text.Json;
using InnerData.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace InnerData;

public class AdminDbContext(DbContextOptions<AdminDbContext> options) : DbContext(options)
{
    public DbSet<AppConfig> AppConfigs { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Station> Stations { get; set; } = null!;
    public DbSet<StationCategory> StationCategories { get; set; } = null!;
    public DbSet<Shift> Shifts { get; set; } = null!;
    public DbSet<MachineStationMapping> MachineStationMappings { get; set; } = null!;
    public DbSet<SupplyWb> Supplies { get; set; } = null!;
    public DbSet<OrderWb> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // StationCategory composite key
        modelBuilder.Entity<StationCategory>()
            .HasKey(sc => new { sc.StationId, sc.CategoryId });

        modelBuilder.Entity<StationCategory>()
            .HasOne(sc => sc.Station)
            .WithMany(s => s.StationCategories)
            .HasForeignKey(sc => sc.StationId);

        modelBuilder.Entity<StationCategory>()
            .HasOne(sc => sc.Category)
            .WithMany()
            .HasForeignKey(sc => sc.CategoryId);

        // Value converter for Category.Filters -> JSON string
        var converter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
            v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions()) ?? new List<string>());

        modelBuilder.Entity<Category>()
            .Property(c => c.Filters)
            .HasConversion(converter);
            
        // Seed single AppConfig row if missing (optional)
        modelBuilder.Entity<AppConfig>().HasData(new AppConfig { Id = 1 });
        
        modelBuilder.Entity<Station>()
            .HasOne(s => s.MachineStationMapping)
            .WithOne(m => m.Station)
            .HasForeignKey<MachineStationMapping>(m => m.StationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MachineStationMapping>()
            .Property(x => x.MacAddress)
            .HasMaxLength(50);

        modelBuilder.Entity<SupplyWb>()
            .HasMany(x => x.Orders)
            .WithMany(x => x.Supplies);
    }
}