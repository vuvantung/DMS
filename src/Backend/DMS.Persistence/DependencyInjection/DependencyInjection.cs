using DMS.Application.Abstractions;
using DMS.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Persistence.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<DmsDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IDmsDbContext>(sp => sp.GetRequiredService<DmsDbContext>());

        return services;
    }
}
