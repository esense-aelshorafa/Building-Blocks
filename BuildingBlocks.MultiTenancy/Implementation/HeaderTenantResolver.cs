using eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions;
using eSense.PlatformX.BuildingBlocks.MultiTenancy.Constants;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Implementation
{
    public class HeaderTenantResolver : ITenantResolver
    {
        private readonly ILogger<HeaderTenantResolver> _logger;

        public HeaderTenantResolver(ILogger<HeaderTenantResolver> logger)
        {
            _logger = logger;
        }

        public Task<Guid?> ResolveAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(TenantConstants.HeaderName, out var tenantIdHeader))
            {
                _logger.LogDebug(
                    "Tenant header '{HeaderName}' not found in request {Method} {Path}",
                    TenantConstants.HeaderName,
                    context.Request.Method,
                    context.Request.Path);
                return Task.FromResult<Guid?>(null);
            }

            var tenantIdString = tenantIdHeader.ToString();

            if (Guid.TryParse(tenantIdString, out var tenantId))
            {
                _logger.LogDebug(
                    "Tenant {TenantId} resolved from header for request {Method} {Path}",
                    tenantId,
                    context.Request.Method,
                    context.Request.Path);
                return Task.FromResult<Guid?>(tenantId);
            }

            _logger.LogWarning(
                "Invalid tenant header format '{TenantId}' for request {Method} {Path}. Expected valid GUID.",
                tenantIdString,
                context.Request.Method,
                context.Request.Path);

            return Task.FromResult<Guid?>(null);
        }
    }
}
