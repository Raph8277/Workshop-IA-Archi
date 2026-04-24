using BookReservation.Domain.Entities;

namespace BookReservation.Domain.Repositories;

public interface ILivreRepository
{
    Task<IReadOnlyCollection<Livre>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Livre?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Livre livre, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
