using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Character
{
    public int CharacterID { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    public int FactionID { get; set; }

    public bool IsAlive { get; set; } = true;

    public bool IsVillain { get; set; }

    public string AbilityDesc { get; set; } = string.Empty;
}
