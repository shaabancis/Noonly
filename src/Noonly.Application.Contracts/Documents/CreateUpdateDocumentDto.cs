using System;
using System.ComponentModel.DataAnnotations;

namespace Noonly.Documents;

public class CreateUpdateDocumentDto
{
    [Required]
    public Guid SpaceId { get; set; }

    [Required]
    [StringLength(512)]
    public string Name { get; set; } = null!;

    [StringLength(256)]
    public string? ContentType { get; set; }

    public long SizeInBytes { get; set; }
    public string? ContentHash { get; set; }
    public string? MetadataJson { get; set; }
    public string? LanguageCode { get; set; }
}
