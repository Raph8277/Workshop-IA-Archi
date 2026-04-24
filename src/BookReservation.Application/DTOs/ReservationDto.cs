namespace BookReservation.Application.DTOs;

public sealed record ReservationDto(Guid Id, Guid LivreId, Guid PersonneId, DateTime DateReservationUtc, string Statut);
