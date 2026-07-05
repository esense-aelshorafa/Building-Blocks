using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.Common.IntegrationEvents
{
    public class IntegrationEvent
    {
        public Guid Id { get; }
        public DateTimeOffset CreatedAt { get; set; }
        public string? CorrelationId { get; set; }
        public Guid TenantId { get; set; }

        public IntegrationEvent()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public IntegrationEvent(Guid tenantId, string? correlationId = null)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTimeOffset.UtcNow;

            TenantId = tenantId;
            CorrelationId = correlationId;
        }
    }
}
