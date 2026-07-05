using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.Common
{
    public interface IAuditableEntity
    {
        Guid? CreatedBy { get; set; }
        DateTimeOffset CreatedAt { get; set; }
        Guid? ModifiedBy { get; set; }
        DateTimeOffset? ModifiedAt { get; set; }

    }
}
