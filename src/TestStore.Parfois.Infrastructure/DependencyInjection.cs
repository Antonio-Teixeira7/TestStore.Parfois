using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TestStore.Parfois.Application.Pedido;
using TestStore.Parfois.Domain.Pedido;
using TestStore.Parfois.Infrastructure.Persistence;
using TestStore.Parfois.Infrastructure.Repositories;

namespace TestStore.Parfois.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("TestStoreParfois"));

        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IPedidoService, PedidoService>();
        services.AddScoped<IStatusService, StatusService>();
        services.AddScoped<IAvaliadorDeStatus, AvaliadorDeStatus>();

        return services;
    }
}
