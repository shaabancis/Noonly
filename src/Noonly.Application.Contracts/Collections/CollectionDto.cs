using System;
using Volo.Abp.Application.Dtos;

namespace Noonly.Collections;

public class CollectionDto : FullAuditedEntityDto<Guid>
{
    public Guid SpaceId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
