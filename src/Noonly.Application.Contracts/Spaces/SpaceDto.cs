using System;
using Volo.Abp.Application.Dtos;

namespace Noonly.Spaces;

public class SpaceDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? MetadataSchemaJson { get; set; }
    public bool IsDefault { get; set; }
}
