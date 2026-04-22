using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Noonly.Spaces;

public class CreateUpdateSpaceDto
{
    [Required]
    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    public string? MetadataSchemaJson { get; set; }
    public bool IsDefault { get; set; }
}
