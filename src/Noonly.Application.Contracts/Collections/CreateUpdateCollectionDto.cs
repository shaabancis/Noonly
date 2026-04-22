using System;
using System.ComponentModel.DataAnnotations;

namespace Noonly.Collections;

public class CreateUpdateCollectionDto
{
    [Required]
    public Guid SpaceId { get; set; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }
}
