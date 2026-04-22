using System;
using Noonly.Pipelines;
using Volo.Abp.Application.Dtos;

namespace Noonly.Pipelines;

public class PipelineDto : FullAuditedEntityDto<Guid>
{
    public Guid SpaceId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int Version { get; set; }
    public PipelineStatus Status { get; set; }
    public string? StepsJson { get; set; }
}
