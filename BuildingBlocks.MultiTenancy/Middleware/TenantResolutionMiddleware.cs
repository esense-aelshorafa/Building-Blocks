using eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions;
using eSense.PlatformX.BuildingBlocks.MultiTenancy.Constants;
using eSense.PlatformX.BuildingBlocks.MultiTenancy.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Middleware
{
    public sealed class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantResolutionMiddleware> _logger;

        public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task<object> InvokeAsync(HttpContext context, ITenantResolver resolver, ITenantContext tenantContext)
        {
            // Check if current path should skip tenant resolution
            if (ShouldSkipTenantResolution(context))
            {
                _logger.LogDebug("Skipping tenant resolution for excluded path: {Path}", context.Request.Path);
                await _next(context);
                return new { statusCode = 200, MsgBoxResult = ("Skipping tenant resolution for excluded path: {Path}", context.Request.Path) }; ;
            }

            var tenantContextImpl = tenantContext as TenantContext;

            if (tenantContextImpl == null)
            {
                _logger.LogError(
                    "ITenantContext is not of type TenantContext. Ensure AddMultiTenancy() is called with the correct implementation.");
                await _next(context);
                return new { statusCode = 400, MsgBoxResult = "ITenantContext is not of type TenantContext. Ensure AddMultiTenancy() is called with the correct implementation." };
            }

            var tenantId = await resolver.ResolveAsync(context);

            if (tenantId.HasValue)
            {
                tenantContextImpl.SetTenant(tenantId.Value);
                _logger.LogDebug(
                    "Tenant {TenantId} set for request {Method} {Path}",
                    tenantId.Value,
                    context.Request.Method,
                    context.Request.Path);

                await _next(context);
                return new { statusCode = 200, context = context };
            }

            _logger.LogDebug(
                "No tenant resolved for request {Method} {Path}, but RequireTenantForProtectedEndpoints is false. Proceeding without tenant.",
                context.Request.Method,
                context.Request.Path);
            await _next(context);
            return new { statusCode = 400, MsgBoxResult = "No tenant resolved for request {Method} {Path}, but RequireTenantForProtectedEndpoints is false. Proceeding without tenant." };
        }

        private bool ShouldSkipTenantResolution(HttpContext context)
        {
            var currentPath = context.Request.Path.Value ?? string.Empty;
            var currentPathArr = currentPath.Split('/');
            var lastIndex = currentPathArr[currentPathArr.Length - 1];
            return lastIndex == "health" || lastIndex == "ready";
        }
    }
}
