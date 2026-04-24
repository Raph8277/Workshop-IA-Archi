using BookReservation.Domain.Entities;
using BookReservation.Domain.Repositories;
using BookReservation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookReservation.Infrastructure.Repositories;

public sealed class PersonneRepository : IPersonneRepository
{
    private readonly AppDbContext _context;

    public PersonneRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Personne>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Personnes.OrderBy(x => x.Nom).ToListAsync(cancellationToken);

    public Task<Personne?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Personnes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Personne personne, CancellationToken cancellationToken = default)
        => await _context.Personnes.AddAsync(personne, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
