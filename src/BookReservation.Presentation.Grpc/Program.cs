using BookReservation.Application.Interfaces;
using BookReservation.Infrastructure.Configuration;
using BookReservation.Infrastructure.Persistence;
using BookReservation.Presentation.Grpc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=bookreservation.db";

builder.Services.AddGrpc();
builder.Services.AddBookReservationInfrastructure(connectionString);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    var facade = scope.ServiceProvider.GetRequiredService<IBookReservationFacade>();
    await facade.SeedAsync();
}

app.MapGrpcService<BookReservationGrpcService>();
app.MapGet("/", () => "BookReservation gRPC server is running.");

app.Run();
