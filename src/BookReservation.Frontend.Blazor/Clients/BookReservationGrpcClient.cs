using BookReservation.Grpc;
using Grpc.Net.Client;

namespace BookReservation.Frontend.Blazor.Clients;

public sealed class BookReservationGrpcClient
{
    private readonly IConfiguration _configuration;

    public BookReservationGrpcClient(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private BookReservationService.BookReservationServiceClient CreateClient()
    {
        var serverUrl = _configuration["Grpc:ServerUrl"] ?? "https://localhost:7298";
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        var channel = GrpcChannel.ForAddress(serverUrl, new GrpcChannelOptions
        {
            HttpHandler = handler
        });

        return new BookReservationService.BookReservationServiceClient(channel);
    }

    public async Task<IReadOnlyCollection<LivreVm>> GetLivresAsync()
    {
        var client = CreateClient();
        var result = await client.GetLivresAsync(new Empty());
        return result.Items.Select(x => new LivreVm(x.Id, x.Titre, x.EstDisponible)).ToArray();
    }

    public async Task<IReadOnlyCollection<PersonneVm>> GetPersonnesAsync()
    {
        var client = CreateClient();
        var result = await client.GetPersonnesAsync(new Empty());
        return result.Items.Select(x => new PersonneVm(x.Id, x.Nom)).ToArray();
    }

    public async Task<IReadOnlyCollection<ReservationVm>> GetReservationsAsync()
    {
        var client = CreateClient();
        var result = await client.GetReservationsAsync(new Empty());
        return result.Items.Select(x => new ReservationVm(x.Id, x.DateReservationUtc, x.Statut)).ToArray();
    }

    public async Task ReserveBookAsync(string livreId, string personneId)
    {
        var client = CreateClient();
        await client.ReserveBookAsync(new ReserveBookRequest { LivreId = livreId, PersonneId = personneId });
    }

    public async Task CancelReservationAsync(string reservationId)
    {
        var client = CreateClient();
        await client.CancelReservationAsync(new CancelReservationRequest { ReservationId = reservationId });
    }
}
