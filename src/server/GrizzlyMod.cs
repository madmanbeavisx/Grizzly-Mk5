using GrizzlyMk5.Model;
using GrizzlyMk5.Spt;
using SPTarkov.Common.Models.Logging;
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
    public SemanticVersioning.Version Version { get; init; } = new("3.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new(">=5.0.0-0 <5.0.1");
    public bool HasPrepatcher { get; init; }
    /// <summary>The test version of this mod has the same item IDs.</summary>
    public List<string>? Incompatibilities { get; init; } = ["com.madmanbeavis.grizzlyspike"];
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

/// <summary>Registers the items and what Peacekeeper sells. It must run before SPT sets up its traders.</summary>
[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1)]
public sealed class GrizzlyMod(
    ItemRegistrar items, WeaponRegistrar weapons, PeacekeeperRegistrar peacekeeper, ISptLogger<GrizzlyMod> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var content = Path.Combine(Path.GetDirectoryName(typeof(GrizzlyMod).Assembly.Location)!, "content");
        // Read everything first, so a broken file stops the mod before it changes anything.
        // The numbers in the file names put every part before whatever accepts it.
        var definitions = Directory.GetFiles(Path.Combine(content, "items"), "*.json").Order(StringComparer.Ordinal)
            .Select(ContentFile.Read<ItemDefinition>).ToList();
        var offers = ContentFile.Read<OfferList>(Path.Combine(content, "offers.json")).Offers;

        foreach (var item in definitions)
        {
            items.Add(item);
            if (item.Preset is { } preset)
                weapons.AddPreset(preset);
            if (item.Mastery is { } mastery)
                weapons.AddToMastery(mastery, item.Id);
        }
        foreach (var offer in offers)
            peacekeeper.Add(offer);

        logger.Success($"GRIZZLY_MK5_OK items={definitions.Count} offers={offers.Count}");
        return Task.CompletedTask;
    }
}
