using BookReservation.Application.Commands;
using BookReservation.Application.Interfaces;
using BookReservation.Domain.Exceptions;
using BookReservation.Grpc;
using Grpc.Core;

namespace BookReservation.Presentation.Grpc.Services;

public sealed class BookReservationGrpcService : BookReservationService.BookReservationServiceBase
{
    private readonly IBookReservationFacade _facade;

    public BookReservationGrpcService(IBookReservationFacade facade)
    {
        _facade = facade;
    }

    public override async Task<LivresReply> GetLivres(Empty request, ServerCallContext context)
    {
        var livres = await _facade.GetLivresAsync(context.CancellationToken);
        var reply = new LivresReply();
        reply.Items.AddRange(livres.Select(x => new LivreReply
        {
            Id = x.Id.ToString(),
            Titre = x.Titre,
            EstDisponible = x.EstDisponible
        }));
        return reply;
    }

    public override async Task<PersonnesReply> GetPersonnes(Empty request, ServerCallContext context)
    {
        var personnes = await _facade.GetPersonnesAsync(context.CancellationToken);
        var reply = new PersonnesReply();
        reply.Items.AddRange(personnes.Select(x => new PersonneReply
        {
            Id = x.Id.ToString(),
            Nom = x.Nom
        }));
        return reply;
    }

    public override async Task<ReservationsReply> GetReservations(Empty request, ServerCallContext context)
    {
        var reservations = await _facade.GetReservationsAsync(context.CancellationToken);
        var reply = new ReservationsReply();
        reply.Items.AddRange(reservations.Select(x => new ReservationReply
        {
            Id = x.Id.ToString(),
            LivreId = x.LivreId.ToString(),
            PersonneId = x.PersonneId.ToString(),
            DateReservationUtc = x.DateReservationUtc.ToString("O"),
            Statut = x.Statut
        }));
        return reply;
    }

    public override async Task<ReservationReply> ReserveBook(ReserveBookRequest request, ServerCallContext context)
    {
        try
        {
            var reservation = await _facade.ReserveBookAsync(
                new ReserveBookCommand(Guid.Parse(request.LivreId), Guid.Parse(request.PersonneId)),
                context.CancellationToken);

            return new ReservationReply
            {
                Id = reservation.Id.ToString(),
                LivreId = reservation.LivreId.ToString(),
                PersonneId = reservation.PersonneId.ToString(),
                DateReservationUtc = reservation.DateReservationUtc.ToString("O"),
                Statut = reservation.Statut
            };
        }
        catch (FormatException)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Identifiant livre ou personne invalide."));
        }
        catch (DomainException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
    }

    public override async Task<Empty> CancelReservation(CancelReservationRequest request, ServerCallContext context)
    {
        try
        {
            await _facade.CancelReservationAsync(new CancelReservationCommand(Guid.Parse(request.ReservationId)), context.CancellationToken);
            return new Empty();
        }
        catch (FormatException)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Identifiant de reservation invalide."));
        }
        catch (DomainException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
    }
}