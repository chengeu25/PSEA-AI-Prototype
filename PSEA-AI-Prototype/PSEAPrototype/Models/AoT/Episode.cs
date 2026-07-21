using System.ComponentModel.DataAnnotations;

namespace PSEAPrototype.Models.AoT;

public class Episode
{
    public int EpisodeID { get; set; }

    public int SeasonID { get; set; }

    public int ArcID { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    public int EpisodeNumber { get; set; }

    public DateTime AirDate { get; set; }
}
