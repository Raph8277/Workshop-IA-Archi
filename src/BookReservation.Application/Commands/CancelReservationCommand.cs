namespace BookReservation.Application.Commands;

public sealed record CancelReservationCommand(Guid ReservationId);
