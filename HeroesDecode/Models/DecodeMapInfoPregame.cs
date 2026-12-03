namespace HeroesDecode.Models;

public sealed class DecodeMapInfoPregame
{
    public string? MapLink { get; set; }

    public string? MapId { get; set; }

    public string? MapTitle { get; set; }

    public int? DocumentId { get; set; }

    public StormRegion DocumentRegion { get; set; }
}
