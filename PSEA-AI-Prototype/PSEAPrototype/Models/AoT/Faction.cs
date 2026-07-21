using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Faction
{
    public int FactionID { get; set; }

    [Required(ErrorMessage = "Faction name is required.")]
    public string Name { get; set; } = string.Empty;
}
