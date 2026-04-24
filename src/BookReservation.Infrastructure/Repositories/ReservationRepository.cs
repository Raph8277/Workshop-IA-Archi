using BookReservation.Domain.Aggregates;
using BookReservation.Domain.Repositories;
using BookReservation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookReservation.Infrastructure.Repositories;

public sealed class ReservationRepository : IReservationRepository
{
    private readonly AppDbContext _context;

    public ReservationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Reservation>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Reservations.OrderByDescending(x => x.DateReservationUtc).ToListAsync(cancellationToken);

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Reservations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> ExistsActiveReservationForBookAsync(Guid livreId, CancellationToken cancellationToken = default)
        => _context.Reservations.AnyAsync(x => x.LivreId == livreId && x.Statut == "Active", cancellationToken);

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
        => await _context.Reservations.AddAsync(reservation, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
