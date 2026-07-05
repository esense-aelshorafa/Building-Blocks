using eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions;
using eSense.PlatformX.BuildingBlocks.MultiTenancy.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMultiTenancy(this IServiceCollection services)
        {
            // Register TenantContext as scoped (per request)
            services.AddScoped<TenantContext>();
            services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());

            return services;
        }

        public static IServiceCollection AddTenantResolver<TResolver>(this IServiceCollection services)
        where TResolver : class, ITenantResolver
        {
            services.AddSingleton<ITenantResolver, TResolver>();
            return services;
        }
    }
}
