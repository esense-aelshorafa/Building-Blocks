using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions
{
    public interface ITenantContext
    {
        Guid TenantId { get; }
        bool IsResolved { get; }
    }
}
