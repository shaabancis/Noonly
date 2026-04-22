using Volo.Abp;
using System;
using Noonly.Skills;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Skills;

/// <summary>
/// A Skill is a versioned, evaluated AI capability endpoint.
/// Each Skill has defined input/output contracts, confidence scoring, and an evaluation suite.
/// </summary>
public class Skill : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; set; }
    public SkillType Type { get; set; }
    public int Version { get; set; } = 1;
    public string? InputSchemaJson { get; set; }
    public string? OutputSchemaJson { get; set; }
    public string? ModelIdentifier { get; set; }
    public double? AccuracyTarget { get; set; }
    public bool IsEnabled { get; set; } = true;

    protected Skill() { }

    public Skill(Guid id, string name, SkillType type, Guid? tenantId = null)
        : base(id)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
        Type = type;
        TenantId = tenantId;
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
    }
}
