using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class StoryArc
{
    [Key]
    public int ArcID { get; set; }

    [Required(ErrorMessage = "Story arc name is required.")]
    public string Name { get; set; } = string.Empty;
}
