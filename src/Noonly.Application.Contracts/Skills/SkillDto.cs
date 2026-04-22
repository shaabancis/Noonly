using System;
using Noonly.Skills;
using Volo.Abp.Application.Dtos;

namespace Noonly.Skills;

public class SkillDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public SkillType Type { get; set; }
    public int Version { get; set; }
    public string? InputSchemaJson { get; set; }
    public string? OutputSchemaJson { get; set; }
    public string? ModelIdentifier { get; set; }
    public double? AccuracyTarget { get; set; }
    public bool IsEnabled { get; set; }
}
