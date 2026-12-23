using System.Text.Json;
using System.Text.Json.Nodes;
using GrizzlyMk5.Model;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using SPTarkov.Server.Core.Utils;

namespace GrizzlyMk5.Spt;

/// <summary>Adds the mod's items through SPT's own item service, and keeps them out of random loot.</summary>
[Injectable(InjectionType.Singleton)]
public sealed class ItemRegistrar(CustomItemService service, TemplateTable templates, ItemConfig itemConfig, JsonUtil json)
{
    public void Add(ItemDefinition item)
    {
        var id = new MongoId(item.Id);
        if (templates.Items.ContainsKey(id))
            throw new InvalidOperationException($"{item.InternalName}: another mod already uses the item ID {item.Id}");
        if (!templates.Items.TryGetValue(new MongoId(item.CloneFrom), out var clone))
            throw new InvalidOperationException($"{item.InternalName}: the game has no item {item.CloneFrom} to copy");

        var result = service.CreateItemFromClone(new NewItemFromCloneDetails
        {
            NewId = id,
            ItemTplToClone = clone.Id,
            ParentId = new MongoId(item.Parent),
            NewItemName = item.InternalName,
            OverrideProperties = Merge(clone, item.OverrideProperties),
            Locales = item.Locales.ToDictionary(text => text.Key, text => new LocaleDetails
            {
                Name = text.Value.Name, ShortName = text.Value.ShortName, Description = text.Value.Description
            }),
            AddToHandbook = true,
            HandbookParentId = item.Handbook.CategoryId,
            HandbookPriceRoubles = item.Handbook.PriceRoubles,
            AddToFleaPriceDb = true,
            FleaPriceRoubles = item.FleaPriceRoubles,
            AddToWeaponShelf = true // SPT does this for weapons only
        }, typeof(ItemRegistrar).Assembly);
        if (!result.Success)
            throw new InvalidOperationException($"{item.InternalName}: {string.Join("; ", result.Errors)}");

        itemConfig.RewardItemBlacklist.Add(id);
        itemConfig.LootableItemBlacklist.Add(id);
    }

    /// <summary>
    /// The copied item's properties with ours on top. SPT would also apply every number we leave out, as 0, so it has to
    /// get the complete set.
    /// </summary>
    private TemplateItemProperties Merge(TemplateItem clone, JsonElement overrides)
    {
        var merged = JsonNode.Parse(json.Serialize(clone.Properties)!)!.AsObject();
        foreach (var property in overrides.EnumerateObject())
            merged[property.Name] = JsonNode.Parse(property.Value.GetRawText());
        return json.Deserialize<TemplateItemProperties>(merged.ToJsonString())!;
    }
}
