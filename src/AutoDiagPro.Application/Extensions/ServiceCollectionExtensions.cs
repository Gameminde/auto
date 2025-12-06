// File: AutoDiagPro.Application/Extensions/ServiceCollectionExtensions.cs

namespace AutoDiagPro.Application.Extensions;

using Microsoft.Extensions.DependencyInjection;
using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Application.Services;
using AutoDiagPro.Infrastructure.Data;
using AutoDiagPro.Infrastructure.Data.Repositories;
using AutoDiagPro.Communication.Security;

/// <summary>
/// Extension methods for registering AutoDiag Pro services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all AutoDiag Pro application services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAutoDiagProServices(this IServiceCollection services)
    {
        // Add infrastructure services
        services.AddAutoDiagProInfrastructure();

        // Add communication services
        services.AddAutoDiagProCommunication();

        // Add application services
        services.AddAutoDiagProApplication();

        return services;
    }

    /// <summary>
    /// Adds infrastructure layer services (repositories, database).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAutoDiagProInfrastructure(this IServiceCollection services)
    {
        // Database context
        services.AddDbContext<AutoDiagDbContext>();

        // Repositories (add more as implemented)
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        // TODO: Add CustomerRepository when implemented
        // TODO: Add DiagnosticSessionRepository when implemented

        return services;
    }

    /// <summary>
    /// Adds communication layer services (security, protocols).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAutoDiagProCommunication(this IServiceCollection services)
    {
        // Security provider factory
        services.AddSingleton<ISecurityProviderFactory, SecurityProviderFactory>();

        return services;
    }

    /// <summary>
    /// Adds application layer services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAutoDiagProApplication(this IServiceCollection services)
    {
        // VCI Device Manager - singleton to persist device list
        services.AddSingleton<VciDeviceManager>();

        // Diagnostic Service - scoped to support multiple sessions
        services.AddScoped<IDiagnosticService, DiagnosticService>();

        return services;
    }
}
