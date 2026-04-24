using BookReservation.Domain.Aggregates;
using BookReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookReservation.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Personne> Personnes => Set<Personne>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livre>(entity =>
        {
            entity.ToTable("Livres");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Titre).HasMaxLength(200).IsRequired();
            entity.Property(x => x.EstDisponible).IsRequired();
        });

        modelBuilder.Entity<Personne>(entity =>
        {
            entity.ToTable("Personnes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nom).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DateReservationUtc).IsRequired();
            entity.Property(x => x.Statut).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => new { x.LivreId, x.Statut });
        });
    }
}
