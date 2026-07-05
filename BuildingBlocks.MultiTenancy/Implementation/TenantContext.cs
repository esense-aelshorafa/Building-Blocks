using eSense.PlatformX.BuildingBlocks.MultiTenancy.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.MultiTenancy.Implementation
{
    public class TenantContext : ITenantContext
    {
        public Guid TenantId { get; internal set; }

        public bool IsResolved { get; internal set; }

        internal void SetTenant(Guid tenantId)
        {
            TenantId = tenantId;
        }

        internal void setResolved(bool isResolved)
        {
            IsResolved = isResolved;
        }
    }
}
