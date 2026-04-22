using Volo.Abp;
using System;
using Noonly.Documents;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Noonly.Documents;

/// <summary>
/// A Document is the core unit of content on the platform.
/// Content is immutable — each change produces a new DocumentVersion.
/// </summary>
public class Document : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
    public Guid SpaceId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? ContentType { get; set; }
    public long SizeInBytes { get; set; }
    public string? ContentHash { get; set; }
    public string? BlobName { get; set; }
    public int VersionNumber { get; set; } = 1;
    public Guid? PreviousVersionId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public string? ExtractedTextPreview { get; set; }
    public string? MetadataJson { get; set; }
    public string? LanguageCode { get; set; }

    protected Document() { }

    public Document(Guid id, Guid spaceId, string name, Guid? tenantId = null)
        : base(id)
    {
        SpaceId = spaceId;
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 512);
        TenantId = tenantId;
    }

    public void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 512);
    }
}
