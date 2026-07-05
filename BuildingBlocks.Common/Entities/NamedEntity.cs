using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.Common.Entities
{
    public class NamedEntity : BaseEntity
    {
        [MaxLength(256)]
        public string NameAr { get; set; } = string.Empty;
        [MaxLength(256)]
        public string NameEn { get; set; } = string.Empty;
    }
}
