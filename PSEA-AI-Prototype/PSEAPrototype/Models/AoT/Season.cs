using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Season
{
    public int SeasonID { get; set; }

    public int SeasonNumber { get; set; }

    [Required(ErrorMessage = "Director is required.")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Producer is required.")]
    public string Producer { get; set; } = string.Empty;

    public int EpisodeCount { get; set; }

    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Studio is required.")]
    public string Studio { get; set; } = string.Empty;
}
