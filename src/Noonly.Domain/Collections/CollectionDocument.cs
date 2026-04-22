using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Collections;

/// <summary>
/// Links a Document to a Collection (many-to-many).
/// </summary>
public class CollectionDocument : CreationAuditedEntity<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public Guid CollectionId { get; set; }
    public Guid DocumentId { get; set; }

    protected CollectionDocument() { }

    public CollectionDocument(Guid id, Guid collectionId, Guid documentId, Guid? tenantId = null)
        : base(id)
    {
        CollectionId = collectionId;
        DocumentId = documentId;
        TenantId = tenantId;
    }
}
