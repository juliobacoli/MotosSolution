using Microsoft.EntityFrameworkCore;
using Mottu.Domain.Entities;

namespace Mottu.Infrastructure.Data;

public class MottuDbContext : DbContext
{
    public MottuDbContext(DbContextOptions<MottuDbContext> options) : base(options) { }

    public DbSet<Motorcycle> Motorcycles => Set<Motorcycle>();
    public DbSet<Courier> Couriers => Set<Courier>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<MotorcycleCreatedEvent2024> MotorcycleCreatedEvents2024 => Set<MotorcycleCreatedEvent2024>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Motorcycle>()
            .HasIndex(m => m.Plate)
            .IsUnique();

        modelBuilder.Entity<Courier>()
            .HasIndex(c => c.Cnpj)
            .IsUnique();

        modelBuilder.Entity<Courier>()
            .HasIndex(c => c.CnhNumber)
            .IsUnique();
    }
}