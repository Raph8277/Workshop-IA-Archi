namespace BookReservation.Domain.Entities;

public class Personne
{
    private Personne() { }

    public Personne(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom est obligatoire.", nameof(nom));

        Id = Guid.NewGuid();
        Nom = nom.Trim();
    }

    public Guid Id { get; private set; }
    public string Nom { get; private set; } = string.Empty;
}
