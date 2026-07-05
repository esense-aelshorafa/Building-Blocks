using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions
{
    public interface ITenantResolver
    {
        Task<Guid?> ResolveAsync(HttpContext context);
    }
}
