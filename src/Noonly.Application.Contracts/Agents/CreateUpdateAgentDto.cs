using System.ComponentModel.DataAnnotations;

namespace Noonly.Agents;

public class CreateUpdateAgentDto
{
    [Required]
    [StringLength(256)]
    public string Name { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    public string? PolicyJson { get; set; }
    public string? AllowedSkillIdsJson { get; set; }
    public string? AllowedCollectionIdsJson { get; set; }
    public bool IsEnabled { get; set; } = true;
}
