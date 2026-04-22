using Volo.Abp;
using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Agents;

/// <summary>
/// An Agent is a named, policy-governed composition of Skills that pursues an outcome.
/// Agents run under explicit policies defining which Skills they may invoke, which Collections
/// they may read, and which actions they may take autonomously vs. propose for human approval.
/// </summary>
public class Agent : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; set; }
    public string? PolicyJson { get; set; }
    public string? AllowedSkillIdsJson { get; set; }
    public string? AllowedCollectionIdsJson { get; set; }
    public bool IsEnabled { get; set; } = true;

    protected Agent() { }

    public Agent(Guid id, string name, Guid? tenantId = null)
        : base(id)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
        TenantId = tenantId;
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
    }
}
