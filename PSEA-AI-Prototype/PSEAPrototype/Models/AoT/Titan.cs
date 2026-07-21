using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Titan
{
    public int TitanID { get; set; }

    [Required(ErrorMessage = "Titan name is required.")]
    public string TitanName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Titan type is required.")]
    public string TitanType { get; set; } = string.Empty;

    public int? ShifterCharacterID { get; set; }
}
