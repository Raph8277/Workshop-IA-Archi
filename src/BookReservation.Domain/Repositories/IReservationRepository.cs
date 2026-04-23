using BookReservation.Domain.Aggregates;

namespace BookReservation.Domain.Repositories;

public interface IReservationRepository
{
    Task<IReadOnlyCollection<Reservation>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsActiveReservationForBookAsync(Guid livreId, CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
