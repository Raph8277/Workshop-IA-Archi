using BookReservation.Domain.Entities;

namespace BookReservation.Domain.Repositories;

public interface IPersonneRepository
{
    Task<IReadOnlyCollection<Personne>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Personne?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Personne personne, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
