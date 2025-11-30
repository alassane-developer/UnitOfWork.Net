using Microsoft.Extensions.DependencyInjection;

namespace UnitOfWork.Net;

public static class ServiceRegistration
{
    public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        services.AddScoped<UnitOfWorkDbContext>();
        services.AddScoped<IUnitOfWorkDbContext>(sp => sp.GetRequiredService<UnitOfWorkDbContext>());
        services.AddScoped<IUnitOfWorkDbContextInternal>(sp => sp.GetRequiredService<UnitOfWorkDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}