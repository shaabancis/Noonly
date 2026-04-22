using Volo.Abp;
using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Collections;

/// <summary>
/// A Collection is a curated grouping of documents — for retrieval, policy, or workflow purposes.
/// </summary>
public class Collection : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public Guid SpaceId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; set; }

    protected Collection() { }

    public Collection(Guid id, Guid spaceId, string name, Guid? tenantId = null)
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
