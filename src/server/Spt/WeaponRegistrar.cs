using GrizzlyMk5.Model;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace GrizzlyMk5.Spt;

/// <summary>Adds what only a weapon has: its default build, and the mastery it counts towards.</summary>
[Injectable(InjectionType.Singleton)]
public sealed class WeaponRegistrar(GlobalTable globals)
{
    public void AddPreset(WeaponPreset preset)
    {
        // SPT finds a preset by its first item, so the weapon comes first.
        var items = preset.Items.OrderBy(part => part.ParentId is not null).Select(FittedItems.Create).ToList();
        globals.ItemPresets.Add(new MongoId(preset.Id), new Preset
        {
            Id = new MongoId(preset.Id),
            Type = "Preset",
            Name = preset.Name,
            ChangeWeaponName = false,
            Parent = items[0].Id,
            Items = items,
            Encyclopedia = items[0].Template
        });
    }

    public void AddToMastery(string mastery, string weapon)
    {
        var existing = globals.Configuration.Mastering.FirstOrDefault(entry => entry.Name == mastery)
            ?? throw new InvalidOperationException($"the game has no weapon mastery {mastery}");
        existing.Templates = [.. existing.Templates, new MongoId(weapon)];
    }
}
