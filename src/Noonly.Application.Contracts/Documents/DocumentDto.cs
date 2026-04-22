using System;
using Noonly.Documents;
using Volo.Abp.Application.Dtos;

namespace Noonly.Documents;

public class DocumentDto : FullAuditedEntityDto<Guid>
{
    public Guid SpaceId { get; set; }
    public string Name { get; set; } = null!;
    public string? ContentType { get; set; }
    public long SizeInBytes { get; set; }
    public string? ContentHash { get; set; }
    public int VersionNumber { get; set; }
    public Guid? PreviousVersionId { get; set; }
    public DocumentStatus Status { get; set; }
    public string? ExtractedTextPreview { get; set; }
    public string? MetadataJson { get; set; }
    public string? LanguageCode { get; set; }
}
