using System.Text.Json;

namespace GrizzlyMk5.Model;

/// <summary>One file in content/items: a copy of a game item with some properties replaced.</summary>
public sealed record ItemDefinition(
    string Id,
    string CloneFrom,
    string Parent,
    string InternalName,
    Dictionary<string, ItemText> Locales,
    HandbookEntry Handbook,
    double FleaPriceRoubles,
    JsonElement OverrideProperties,
    string? Mastery = null,
    WeaponPreset? Preset = null);

public sealed record ItemText(string Name, string ShortName, string Description);

public sealed record HandbookEntry(string CategoryId, double PriceRoubles);

/// <summary>The default build of a weapon. The weapon itself is the part without a parent.</summary>
public sealed record WeaponPreset(string Id, string Name, List<FittedPart> Items);

/// <summary>A part in a slot of another part.</summary>
public sealed record FittedPart(string Id, string Tpl, string? ParentId = null, string? SlotId = null);

/// <summary>content/offers.json: what Peacekeeper sells.</summary>
public sealed record OfferList(List<Offer> Offers);

/// <summary>The offer's ID is also the ID of the item it sells, so that is the parent of its parts.</summary>
public sealed record Offer(string OfferId, string Item, int LoyaltyLevel, int Dollars, int Stock, List<FittedPart>? Parts = null);
