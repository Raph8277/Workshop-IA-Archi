using BookReservation.Domain.Entities;
using BookReservation.Domain.Repositories;
using BookReservation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookReservation.Infrastructure.Repositories;

public sealed class LivreRepository : ILivreRepository
{
    private readonly AppDbContext _context;

    public LivreRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Livre>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Livres.OrderBy(x => x.Titre).ToListAsync(cancellationToken);

    public Task<Livre?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Livres.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Livre livre, CancellationToken cancellationToken = default)
        => await _context.Livres.AddAsync(livre, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
