using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class CharacterImage
{
    [Key]
    public int ImageID { get; set; }

    public int CharacterID { get; set; }

    public byte[] ImageData { get; set; } = Array.Empty<byte>();

    [Required(ErrorMessage = "Content type is required.")]
    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
