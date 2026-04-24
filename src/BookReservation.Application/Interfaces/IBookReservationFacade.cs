using BookReservation.Application.Commands;
using BookReservation.Application.DTOs;

namespace BookReservation.Application.Interfaces;

public interface IBookReservationFacade
{
    Task<IReadOnlyCollection<LivreDto>> GetLivresAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PersonneDto>> GetPersonnesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservationDto>> GetReservationsAsync(CancellationToken cancellationToken = default);
    Task<ReservationDto> ReserveBookAsync(ReserveBookCommand command, CancellationToken cancellationToken = default);
    Task CancelReservationAsync(CancelReservationCommand command, CancellationToken cancellationToken = default);
    Task SeedAsync(CancellationToken cancellationToken = default);
}
