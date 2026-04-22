using System;
using System.ComponentModel.DataAnnotations;
using Noonly.Pipelines;

namespace Noonly.Pipelines;

public class CreateUpdatePipelineDto
{
    [Required]
    public Guid SpaceId { get; set; }

    [Required]
    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    public PipelineStatus Status { get; set; }
    public string? StepsJson { get; set; }
}
