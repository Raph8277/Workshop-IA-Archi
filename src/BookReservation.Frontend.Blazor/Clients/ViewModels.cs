namespace BookReservation.Frontend.Blazor.Clients;

public sealed record LivreVm(string Id, string Titre, bool EstDisponible);
public sealed record PersonneVm(string Id, string Nom);
public sealed record ReservationVm(string Id, string DateReservationUtc, string Statut);
