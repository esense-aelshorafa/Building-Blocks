using eSense.PlatformX.BuildingBlocks.MultiTenancy.Middleware;
using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseMultiTenancy(this IApplicationBuilder app)
        {
            return app.UseMiddleware<TenantResolutionMiddleware>();
        }

        /// <summary>
        /// Registers the <see cref="TenantResolutionMiddleware"/> in the ASP.NET Core pipeline.
        /// Alias for <see cref="UseMultiTenancy"/> — use whichever name reads better at the call site.
        /// </summary>
        public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
        {
            return app.UseMiddleware<TenantResolutionMiddleware>();
        }
    }
}
