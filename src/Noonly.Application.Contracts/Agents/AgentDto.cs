using System;
using Volo.Abp.Application.Dtos;

namespace Noonly.Agents;

public class AgentDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? PolicyJson { get; set; }
    public string? AllowedSkillIdsJson { get; set; }
    public string? AllowedCollectionIdsJson { get; set; }
    public bool IsEnabled { get; set; }
}
