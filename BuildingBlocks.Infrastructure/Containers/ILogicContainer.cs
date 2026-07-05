using System.Text.Json.Serialization;
using eSense.PlatformX.BuildingBlocks.Common.Enums;

namespace eSense.PlatformX.BuildingBlocks.Infrastructure.Containers
{
    public class ILogicContainer
    {
        [JsonIgnore]
        ContainerType Type { get; }
    }
}
