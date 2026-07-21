using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Appearance
{
    public int AppearanceID { get; set; }

    public int EpisodeID { get; set; }

    public int CharacterID { get; set; }

    [Required(ErrorMessage = "Role in episode is required.")]
    public string RoleInEpisode { get; set; } = string.Empty;
}
