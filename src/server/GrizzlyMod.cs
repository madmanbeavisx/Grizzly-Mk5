using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace GrizzlyMk5;

public sealed record GrizzlyMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.madmanbeavis.grizzlymk5";
    /// <summary>The Forge allows only letters and numbers here.</summary>
    public string Name { get; init; } = "LARGrizzlyWinMagMk5";
    public string Author { get; init; } = "MadManBeavis";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("3.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new(">=5.0.0-0 <5.1.0");
    public bool HasPrepatcher { get; init; }
    /// <summary>The test version of this mod has the same item IDs.</summary>
    public List<string>? Incompatibilities { get; init; } = ["com.madmanbeavis.grizzlyspike"];
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = new() { ["com.wtt.commonlib"] = new(">=4.0.0 <5.0.0") };
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

/// <summary>Has WTT-CommonLib add everything in the db folder. It must run before SPT sets up its traders, or a restock loses the offers.</summary>
[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1)]
public sealed class GrizzlyMod(WTTServerCommonLib.WTTServerCommonLib wtt, LootBlacklist loot) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var mod = typeof(GrizzlyMod).Assembly;
        await wtt.CustomItemServiceExtended.CreateCustomItems(mod); // the presets and the mastery too
        await wtt.CustomAssortSchemeService.CreateCustomAssortSchemes(mod);
        await loot.AddItemsOf(mod);
    }
}
