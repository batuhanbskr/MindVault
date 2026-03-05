using Microsoft.Extensions.DependencyInjection;
using MindVault.Application.Services;

namespace MindVault.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // IMemoryService isteyene MemoryService ver
        services.AddScoped<IMemoryService, MemoryService>();

        return services;
    }
}