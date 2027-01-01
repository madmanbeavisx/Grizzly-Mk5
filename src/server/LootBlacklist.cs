using System.Reflection;
using System.Text.Json;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using WTTServerCommonLib.Helpers;

namespace GrizzlyMk5;

/// <summary>
/// Keeps the mod's items out of random loot and rewards. CommonLib only has SPT's complete blacklist, which is stricter.
/// </summary>
[Injectable(InjectionType.Singleton)]
public sealed class LootBlacklist(ConfigHelper files, ItemConfig itemConfig)
{
    public async Task AddItemsOf(Assembly mod)
    {
        // Never await a result with a CommonLib type in it: SPT may read this DLL before CommonLib's, and would then refuse it.
        var folder = Path.Combine(Path.GetDirectoryName(mod.Location)!, "db", "CustomItems");
        foreach (var id in (await files.LoadAllJsonFiles<Dictionary<string, JsonElement>>(folder)).SelectMany(file => file.Keys))
        {
            itemConfig.RewardItemBlacklist.Add(new MongoId(id));
            itemConfig.LootableItemBlacklist.Add(new MongoId(id));
        }
    }
}
