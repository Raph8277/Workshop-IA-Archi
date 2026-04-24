namespace BookReservation.Domain.Entities;

public class Livre
{
    private Livre() { }

    public Livre(string titre)
    {
        if (string.IsNullOrWhiteSpace(titre))
            throw new ArgumentException("Le titre est obligatoire.", nameof(titre));

        Id = Guid.NewGuid();
        Titre = titre.Trim();
        EstDisponible = true;
    }

    public Guid Id { get; private set; }
    public string Titre { get; private set; } = string.Empty;
    public bool EstDisponible { get; private set; }

    public void MarquerIndisponible() => EstDisponible = false;
    public void MarquerDisponible() => EstDisponible = true;
}
