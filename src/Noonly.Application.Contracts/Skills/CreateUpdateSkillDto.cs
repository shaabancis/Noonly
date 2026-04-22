using System.ComponentModel.DataAnnotations;
using Noonly.Skills;

namespace Noonly.Skills;

public class CreateUpdateSkillDto
{
    [Required]
    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public SkillType Type { get; set; }

    public string? InputSchemaJson { get; set; }
    public string? OutputSchemaJson { get; set; }
    public string? ModelIdentifier { get; set; }
    public double? AccuracyTarget { get; set; }
    public bool IsEnabled { get; set; } = true;
}
