namespace HeroesDecode;

public sealed class JsonAdditonalOptions
{
    public bool HasTrackerEvents { get; set; }

    public bool HasGameEvents { get; set; }

    public bool HasLicenseCatalog { get; set; }

    public bool HasPlayerLicenseIds { get; set; }

    public bool HasPlayerAbilityCommands { get; set; }

    public bool IncludeAllMessageEvents { get; set; }

    public bool NoJsonDislay { get; set; }

    public string? OutputDirectory { get; set; }
}
