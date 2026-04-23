namespace BookReservation.Application.Commands;

public sealed record ReserveBookCommand(Guid LivreId, Guid PersonneId);
