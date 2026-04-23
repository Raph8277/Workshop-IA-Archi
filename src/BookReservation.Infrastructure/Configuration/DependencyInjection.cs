using BookReservation.Application.Interfaces;
using BookReservation.Application.UseCases;
using BookReservation.Domain.Repositories;
using BookReservation.Infrastructure.Persistence;
using BookReservation.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookReservation.Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddBookReservationInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ILivreRepository, LivreRepository>();
        services.AddScoped<IPersonneRepository, PersonneRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IBookReservationFacade, BookReservationFacade>();

        return services;
    }
}
