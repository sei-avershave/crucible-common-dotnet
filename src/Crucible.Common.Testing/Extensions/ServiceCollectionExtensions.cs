// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using Microsoft.Extensions.DependencyInjection;

namespace Crucible.Common.Testing.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RemoveService<I>(this IServiceCollection services) where I : class
    {
        var existingService = FindService<I>(services);
        if (existingService != null) services.Remove(existingService);
        return services;
    }

    public static void RemoveServices<I>(this IServiceCollection services) where I : class
    {
        var existingServices = FindServices<I>(services);
        foreach (var service in existingServices)
            services.Remove(service);
    }

    public static IServiceCollection ReplaceService<I, C>(this IServiceCollection services, bool allowMultipleReplace = false)
        where I : class where C : class, I
    {
        if (allowMultipleReplace)
            RemoveServices<I>(services);
        else
            RemoveService<I>(services);

        services.AddScoped<I, C>();
        return services;
    }

    public static IServiceCollection ReplaceService<I, C>(this IServiceCollection services, C replacement)
        where I : class where C : class, I
    {
        RemoveService<I>(services);
        services.AddSingleton<I>(replacement);
        return services;
    }

    public static IServiceCollection ReplaceService<C>(this IServiceCollection services, C replacement) where C : class
    {
        RemoveService<C>(services);
        services.AddSingleton(replacement);
        return services;
    }

    public static ServiceDescriptor? FindService<T>(this IServiceCollection services) where T : class
    {
        return services.SingleOrDefault(d => d.ServiceType == typeof(T));
    }

    public static ServiceDescriptor[] FindServices<I>(this IServiceCollection services) where I : class
    {
        return services.Where(d => d.ServiceType == typeof(I)).ToArray();
    }
}
