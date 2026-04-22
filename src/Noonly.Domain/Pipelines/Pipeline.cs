using Volo.Abp;
using System;
using Noonly.Pipelines;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Pipelines;

/// <summary>
/// A Pipeline defines a sequence of processing steps applied to ingested documents.
/// Pipelines are versioned and replayable.
/// </summary>
public class Pipeline : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public Guid SpaceId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; set; }
    public int Version { get; set; } = 1;
    public PipelineStatus Status { get; set; } = PipelineStatus.Draft;
    public string? StepsJson { get; set; }

    protected Pipeline() { }

    public Pipeline(Guid id, Guid spaceId, string name, Guid? tenantId = null)
        : base(id)
    {
        SpaceId = spaceId;
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
        TenantId = tenantId;
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 256);
    }
}
