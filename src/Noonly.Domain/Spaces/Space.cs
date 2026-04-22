using Volo.Abp;
using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Spaces;

/// <summary>
/// A Space is a logical container within a tenant for organizing documents, collections, and pipelines.
/// </summary>
public class Space : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; set; }
    public string? MetadataSchemaJson { get; set; }
    public bool IsDefault { get; set; }

    protected Space() { }

    public Space(Guid id, string name, Guid? tenantId = null)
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
