using BookReservation.Application.Commands;
using BookReservation.Application.DTOs;
using BookReservation.Application.Interfaces;
using BookReservation.Domain.Aggregates;
using BookReservation.Domain.Entities;
using BookReservation.Domain.Exceptions;
using BookReservation.Domain.Repositories;

namespace BookReservation.Application.UseCases;

public sealed class BookReservationFacade : IBookReservationFacade
{
    private readonly ILivreRepository _livreRepository;
    private readonly IPersonneRepository _personneRepository;
    private readonly IReservationRepository _reservationRepository;

    public BookReservationFacade(
        ILivreRepository livreRepository,
        IPersonneRepository personneRepository,
        IReservationRepository reservationRepository)
    {
        _livreRepository = livreRepository;
        _personneRepository = personneRepository;
        _reservationRepository = reservationRepository;
    }

    public async Task<IReadOnlyCollection<LivreDto>> GetLivresAsync(CancellationToken cancellationToken = default)
    {
        var livres = await _livreRepository.GetAllAsync(cancellationToken);
        return livres.Select(x => new LivreDto(x.Id, x.Titre, x.EstDisponible)).ToArray();
    }

    public async Task<IReadOnlyCollection<PersonneDto>> GetPersonnesAsync(CancellationToken cancellationToken = default)
    {
        var personnes = await _personneRepository.GetAllAsync(cancellationToken);
        return personnes.Select(x => new PersonneDto(x.Id, x.Nom)).ToArray();
    }

    public async Task<IReadOnlyCollection<ReservationDto>> GetReservationsAsync(CancellationToken cancellationToken = default)
    {
        var reservations = await _reservationRepository.GetAllAsync(cancellationToken);
        return reservations.Select(x => new ReservationDto(x.Id, x.LivreId, x.PersonneId, x.DateReservationUtc, x.Statut)).ToArray();
    }

    public async Task<ReservationDto> ReserveBookAsync(ReserveBookCommand command, CancellationToken cancellationToken = default)
    {
        var livre = await _livreRepository.GetByIdAsync(command.LivreId, cancellationToken)
            ?? throw new DomainException("Livre introuvable.");

        var personne = await _personneRepository.GetByIdAsync(command.PersonneId, cancellationToken)
            ?? throw new DomainException("Personne introuvable.");

        _ = personne;

        var reservationDejaActive = await _reservationRepository
            .ExistsActiveReservationForBookAsync(command.LivreId, cancellationToken);

        var reservation = Reservation.Create(livre.Id, command.PersonneId, livre.EstDisponible, reservationDejaActive);
        livre.MarquerIndisponible();

        await _reservationRepository.AddAsync(reservation, cancellationToken);
        await _reservationRepository.SaveChangesAsync(cancellationToken);
        await _livreRepository.SaveChangesAsync(cancellationToken);

        return new ReservationDto(reservation.Id, reservation.LivreId, reservation.PersonneId, reservation.DateReservationUtc, reservation.Statut);
    }

    public async Task CancelReservationAsync(CancelReservationCommand command, CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdAsync(command.ReservationId, cancellationToken)
            ?? throw new DomainException("Réservation introuvable.");

        reservation.Annuler();

        var livre = await _livreRepository.GetByIdAsync(reservation.LivreId, cancellationToken)
            ?? throw new DomainException("Livre introuvable.");

        livre.MarquerDisponible();

        await _reservationRepository.SaveChangesAsync(cancellationToken);
        await _livreRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var livresSeed = new[]
        {
            "Domain-Driven Design",
            "Patterns of Enterprise Application Architecture",
            "Clean Architecture",
            "Implementing Domain-Driven Design",
            "The Pragmatic Programmer",
            "Refactoring",
            "Working Effectively with Legacy Code",
            "Microservices Patterns"
        };

        var personnesSeed = new[]
        {
            "Emmanuel Macron",
            "François Hollande",
            "Nicolas Sarkozy",
            "Jacques Chirac",
            "François Mitterrand"
        };

        var livres = await _livreRepository.GetAllAsync(cancellationToken);
        var titresExistants = livres
            .Select(x => x.Titre)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var livresAjoutes = false;
        foreach (var titre in livresSeed)
        {
            if (titresExistants.Contains(titre))
                continue;

            await _livreRepository.AddAsync(new Livre(titre), cancellationToken);
            livresAjoutes = true;
        }

        if (livresAjoutes)
            await _livreRepository.SaveChangesAsync(cancellationToken);

        var personnes = await _personneRepository.GetAllAsync(cancellationToken);
        var nomsExistants = personnes
            .Select(x => x.Nom)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var personnesAjoutees = false;
        foreach (var nom in personnesSeed)
        {
            if (nomsExistants.Contains(nom))
                continue;

            await _personneRepository.AddAsync(new Personne(nom), cancellationToken);
            personnesAjoutees = true;
        }

        if (personnesAjoutees)
            await _personneRepository.SaveChangesAsync(cancellationToken);
    }
}