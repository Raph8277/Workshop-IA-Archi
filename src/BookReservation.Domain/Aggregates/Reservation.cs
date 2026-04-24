using BookReservation.Domain.Exceptions;

namespace BookReservation.Domain.Aggregates;

public class Reservation
{
    private Reservation() { }

    private Reservation(Guid livreId, Guid personneId, DateTime dateReservationUtc)
    {
        Id = Guid.NewGuid();
        LivreId = livreId;
        PersonneId = personneId;
        DateReservationUtc = dateReservationUtc;
        Statut = "Active";
    }

    public Guid Id { get; private set; }
    public Guid LivreId { get; private set; }
    public Guid PersonneId { get; private set; }
    public DateTime DateReservationUtc { get; private set; }
    public string Statut { get; private set; } = string.Empty;

    public static Reservation Create(Guid livreId, Guid personneId, bool livreDisponible, bool reservationDejaActive)
    {
        if (livreId == Guid.Empty)
            throw new DomainException("Le livre est obligatoire.");

        if (personneId == Guid.Empty)
            throw new DomainException("La personne est obligatoire.");

        if (!livreDisponible)
            throw new DomainException("Le livre n'est pas disponible.");

        if (reservationDejaActive)
            throw new DomainException("Le livre possède déjà une réservation active.");

        return new Reservation(livreId, personneId, DateTime.UtcNow);
    }

    public void Annuler()
    {
        if (Statut == "Cancelled")
            throw new DomainException("La réservation est déjà annulée.");

        Statut = "Cancelled";
    }
}
