using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Web;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace OpenWide.Server;

public record OpenWideModMetadata : IModMetadata, IModBlazorMetadata
{
    // Same GUID as the client plugin, so the Forge sees one mod.
    public string ModGuid { get; init; } = "com.vrdoktor.openwide";
    public string Name { get; init; } = "Open Wide";
    public string Author { get; init; } = "VRDoktor";
    public List<string>? Contributors { get; init; } = ["dvize", "v-engelowski", "thuynguyentrungdang", "ArchangelWTF", "RainbowPC"];
    public Version Version { get; init; } = new("1.2.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; } = [];
    public Dictionary<string, Range>? ModDependencies { get; init; } = [];
    public string? Url { get; init; } = "https://github.com/DeltaTwozero/SPT_OpenWide";
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;

    public string? WWWRootUrl { get; init; }
    public string? HomePage { get; init; } = "/openwide";
    public string? HomePageDescription { get; init; } = "Choose which ammo and melee weapons can force open key-locked doors.";
}
